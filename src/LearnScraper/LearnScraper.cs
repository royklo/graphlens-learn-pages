using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;

namespace LearnScraper;

// Complete is true only when every listed page was read and the archive and its stamp were written. Summary says what
// happened, with the failure reasons counted when it is not complete.
public record ScrapeResult(bool Complete, string Summary);

// Scrapes the Markdown form of every Graph API page that the Microsoft Learn tables of contents or the Graph sitemaps
// list (each misses pages the other has: the sitemaps add 1,338 pages), at a steady rate, and stores them in pagesDir.
// Learn blocks an IP for about 12 minutes after roughly 1,700 requests in a few minutes, answering 429 without Retry-After.
// Measured 2026-10-15: 4 requests a second read all 10,583 table-of-contents pages in 44 minutes and 8 a second read
// 3,000 pages, both without a block; 6 a second sits between them. A block is waited out once and the scrape resumes at
// half the rate, gaining one request a second back per 50 pages read; a second block stops it. budget bounds the whole
// scrape; tests pass a high rate and zero waits.
public class LearnScraper(HttpClient httpClient, ILogger<LearnScraper> logger, string pagesDir, double rate = 6, int maxInFlight = 8,
    TimeSpan? budget = null, TimeSpan? blockWait = null, TimeSpan? backoff = null)
{
    public const string LearnApiBase = "https://learn.microsoft.com/en-us/graph/api/";
    private static readonly (string Version, string View)[] Views = [("v1.0", "graph-rest-1.0"), ("beta", "graph-rest-beta")];
    private const string Throttled = "HTTP 429";
    private const string SitemapIndex = "https://learn.microsoft.com/_sitemaps/sitemapindex.xml";
    // About 33 minutes of scraping (11,921 pages at 6 a second) plus one 20-minute block wait, inside the 90-minute job.
    private readonly TimeSpan _budget = budget ?? TimeSpan.FromMinutes(75);
    private readonly TimeSpan _blockWait = blockWait ?? TimeSpan.FromMinutes(20);
    private readonly TimeSpan _backoff = backoff ?? TimeSpan.FromSeconds(1);
    private readonly double _maxRate = rate;
    private double _rate = rate;
    private int _streak;
    private readonly object _rateLock = new();
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
    private readonly SemaphoreSlim _pace = new(1);
    private TimeSpan _next;
    private IAsyncPolicy<HttpResponseMessage>? _tocPolicy, _pagePolicy;

    // Server errors and a page answered with something other than Markdown (an HTML error or challenge page) are retried
    // a few times; the caller says whether Markdown is expected, as the table of contents is JSON. A 429 is never retried
    // here: it means Learn has blocked the IP, and retrying would only add requests to the block.
    private IAsyncPolicy<HttpResponseMessage> Policy(bool markdown) => markdown
        ? _pagePolicy ??= BuildPolicy(response => response.IsSuccessStatusCode && response.Content.Headers.ContentType?.MediaType != "text/markdown")
        : _tocPolicy ??= BuildPolicy(_ => false);

    private IAsyncPolicy<HttpResponseMessage> BuildPolicy(Func<HttpResponseMessage, bool> wrongMedia) => HttpPolicyExtensions.HandleTransientHttpError()
        .OrResult(wrongMedia)
        .WaitAndRetryAsync(3, attempt => _backoff * Math.Pow(2, attempt),
            (outcome, _) => outcome.Result?.Dispose());

    public async Task<ScrapeResult> FetchAsync(CancellationToken ct = default)
    {
        // One deadline for the whole scrape: it also cancels in-flight requests and the block wait, so a throttled night
        // cannot run the job into its timeout. The caller's own cancellation still propagates.
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(_budget);
        var items = new List<(string Version, string View, string Page)>();
        var read = new ConcurrentDictionary<(string Version, string View, string Page), bool>();
        var failed = new ConcurrentDictionary<(string Version, string View, string Page), string>();
        var throttled = new ConcurrentDictionary<(string Version, string View, string Page), bool>();
        // Every page read, normalised: about 61 MB of text, local to this scrape so a reused scraper stores only its own.
        var pages = new ConcurrentBag<LearnPage>();
        try
        {
            var listed = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            foreach (var (version, view) in Views)
            {
                using var toc = await GetAsync($"{LearnApiBase}toc.json?view={view}", markdown: false, deadline.Token);
                if (!toc.IsSuccessStatusCode) return new(false, $"{version} table of contents: HTTP {(int)toc.StatusCode}");
                listed[view] = new SortedSet<string>(Pages(await toc.Content.ReadAsStringAsync(deadline.Token)), StringComparer.OrdinalIgnoreCase);
            }
            // A sitemap that cannot be read fails the scrape: its pages would otherwise be deleted from the archive.
            using (var index = await GetAsync(SitemapIndex, markdown: false, deadline.Token))
            {
                if (!index.IsSuccessStatusCode) return new(false, $"Learn sitemap index: HTTP {(int)index.StatusCode}");
                var sitemaps = GraphSitemaps(Sitemap(await index.Content.ReadAsStringAsync(deadline.Token), "sitemapindex")).ToList();
                if (sitemaps.Count == 0) return new(false, "Learn sitemap index lists no Graph sitemap.");
                foreach (var url in sitemaps)
                {
                    using var sitemap = await GetAsync(url, markdown: false, deadline.Token);
                    if (!sitemap.IsSuccessStatusCode) return new(false, $"Learn sitemap {url}: HTTP {(int)sitemap.StatusCode}");
                    foreach (var (view, page) in SitemapPages(Sitemap(await sitemap.Content.ReadAsStringAsync(deadline.Token), "urlset")))
                        if (listed.TryGetValue(view, out var known)) known.Add(page);
                }
            }
            foreach (var (version, view) in Views) items.AddRange(listed[view].Select(page => (version, view, page)));
            logger.LogInformation("Fetching {Count} Microsoft Learn Graph API pages at {Rate} a second", items.Count, _maxRate);

            var queue = items.ToList();
            for (var blocks = 0; ; blocks++)
            {
                // Once Learn answers 429, the pages not yet requested are set aside unrequested and retried after the wait.
                var blocked = false;
                await Parallel.ForEachAsync(queue, new ParallelOptions { MaxDegreeOfParallelism = maxInFlight, CancellationToken = deadline.Token }, async (item, token) =>
                {
                    if (Volatile.Read(ref blocked)) { throttled[item] = true; return; }
                    var reason = await TryFetchAsync(item, pages, token);
                    if (reason == Throttled) { Volatile.Write(ref blocked, true); throttled[item] = true; }
                    else if (reason is not null) failed[item] = reason;
                    else
                    {
                        read.TryAdd(item, true);
                        Recover();
                        if (read.Count % 1000 == 0)
                            logger.LogInformation("{Read} of {Count} Learn pages read after {Minutes:0.0} minutes", read.Count, items.Count, _clock.Elapsed.TotalMinutes);
                    }
                });
                if (throttled.IsEmpty) break;
                if (blocks == 1)
                {
                    logger.LogWarning("Learn blocked the scrape again after {Read} of {Count} pages; stopping", read.Count, items.Count);
                    break;
                }
                lock (_rateLock) { _rate = Math.Max(0.5, _rate / 2); _streak = 0; }
                logger.LogWarning("Learn blocked the scrape after {Read} of {Count} pages (HTTP 429); waiting {Minutes} minutes once, then {Rate} a second", read.Count, items.Count, _blockWait.TotalMinutes, _rate);
                await Task.Delay(_blockWait, deadline.Token);
                queue = throttled.Keys.ToList();
                throttled.Clear();
            }
            foreach (var item in throttled.Keys) failed[item] = Throttled;
            logger.LogInformation("{Read} of {Count} Learn pages read in {Minutes:0.0} minutes", read.Count, items.Count, _clock.Elapsed.TotalMinutes);
            // The archive mirrors the scrape, so any missing page would be deleted from it: a partial scrape writes nothing.
            if (items.Count == 0 || !failed.IsEmpty)
                return new(false, $"{Tally(failed.Count, items.Count, failed.Values)}.");
            // A 404 counts as an absent page, so Learn answering 404 for everything would read as a complete scrape and
            // wipe the public archive. Real nights store all listed pages (12,187 of 12,187 on 2026-11-26), so fewer than
            // 90% stored means Learn is broken, not that the pages are gone.
            if (pages.Count * 10 < items.Count * 9)
                return new(false, $"Only {pages.Count} of {items.Count} listed Learn pages stored, the rest answered 404; at least 90% are needed.");
            var written = Archive(pagesDir, pages);
            return new(true, $"{pages.Count} Learn pages stored, {written} changed.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        // Only the scrape's own deadline lands here; an HttpClient timeout (3 minutes) falls through to the handler below.
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
            // The deadline expired: every page not yet read counts, as throttled when Learn refused it, otherwise "deadline".
            if (items.Count == 0) return new(false, $"Learn table of contents not read within {_budget.TotalMinutes:0} minutes.");
            foreach (var item in throttled.Keys) failed.TryAdd(item, Throttled);
            foreach (var item in items.Where(item => !read.ContainsKey(item))) failed.TryAdd(item, "deadline");
            return new(false, $"{Tally(failed.Count, items.Count, failed.Values)}.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Microsoft Learn scrape failed");
            return new(false, ex.Message);
        }
    }

    // Only a complete scrape gets here, because the archive deletes every page it is not given. The archive is this
    // repository's only output, so a write failure is not caught here: it fails the scrape. The stamp follows the pages,
    // so it only ever describes a night that was swapped in whole.
    private int Archive(string dir, IReadOnlyCollection<LearnPage> pages)
    {
        var written = LearnPageArchive.Write(dir, pages);
        LearnPageArchive.WriteStamp(dir, DateTimeOffset.UtcNow);
        logger.LogInformation("Learn page archive: {Written} of {Count} pages changed in {Dir}", written, pages.Count, dir);
        return written;
    }

    // "336 of 10582 Learn pages failed (HTTP 429×310, media text/html×26)": the reasons say why.
    internal static string Tally(int failed, int total, IEnumerable<string> reasons) =>
        $"{failed} of {total} Learn pages failed" + (failed == 0 ? "" : $" ({string.Join(", ", reasons.GroupBy(reason => reason)
            .OrderByDescending(group => group.Count()).ThenBy(group => group.Key, StringComparer.Ordinal).Select(group => $"{group.Key}×{group.Count()}"))})");

    // Null when the page was read; otherwise why not. A 404 is an absent page, and anything that is not Markdown counts as a failure.
    private async Task<string?> TryFetchAsync((string Version, string View, string Page) item, ConcurrentBag<LearnPage> pages, CancellationToken ct)
    {
        try
        {
            using var response = await GetAsync($"{LearnApiBase}{item.Page}?view={item.View}&accept=text/markdown", markdown: true, ct);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            if (!response.IsSuccessStatusCode) return $"HTTP {(int)response.StatusCode}";
            var media = response.Content.Headers.ContentType?.MediaType;
            if (media != "text/markdown") return $"media {media ?? "none"}";
            var markdown = await response.Content.ReadAsStringAsync(ct);
            var stored = LearnPageArchive.Normalise(markdown);
            // GraphLens refuses a stored page over MaxPageBytes, so committing one would fail the consumer every night.
            // Failing the page here keeps the reason visible in this run's summary instead. The cap applies to the bytes
            // written, which is what GraphLens measures.
            if (System.Text.Encoding.UTF8.GetByteCount(stored) > LearnPageArchive.MaxPageBytes) return $"over {LearnPageArchive.MaxPageBytes} bytes";
            pages.Add(new(item.Version, item.Page, stored));
            return null;
        }
        catch (Exception ex) when (!ct.IsCancellationRequested) { return ex is TaskCanceledException ? "timeout" : ex.GetType().Name; }
    }

    private Task<HttpResponseMessage> GetAsync(string url, bool markdown, CancellationToken ct) => Policy(markdown).ExecuteAsync(async token =>
    {
        await PaceAsync(token);
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("graphlens-learn-pages/1.0 (+https://github.com/royklo/graphlens-learn-pages)");
        return await httpClient.SendAsync(request, token);
    }, ct);

    // Every request, retries included, starts at least one spacing after the previous one. The next slot is counted from
    // the actual send, so a stall never turns into a catch-up burst: such a burst is exactly what makes Learn block.
    private async Task PaceAsync(CancellationToken ct)
    {
        await _pace.WaitAsync(ct);
        try
        {
            var wait = _next - _clock.Elapsed;
            if (wait > TimeSpan.Zero) await Task.Delay(wait, ct);
            double current;
            lock (_rateLock) current = _rate;
            _next = _clock.Elapsed + TimeSpan.FromSeconds(1 / current);
        }
        finally { _pace.Release(); }
    }

    internal double CurrentRate { get { lock (_rateLock) return _rate; } }

    // After a block the rate is halved; every 50 pages read win one request a second back, up to the configured rate.
    private void Recover()
    {
        lock (_rateLock)
            if (_rate < _maxRate && ++_streak % 50 == 0) _rate = Math.Min(_maxRate, _rate + 1);
    }

    // A sitemap must be a complete XML document with the expected root: a truncated response or an HTML challenge page
    // would otherwise yield only some pages, and the missing ones would be deleted from the archive. DTDs and external
    // resolution stay off, as the document comes from the network.
    internal static string Sitemap(string xml, string root)
    {
        try
        {
            using var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            if (XDocument.Load(reader).Root?.Name.LocalName == root) return xml;
        }
        catch (XmlException) { }
        throw new FormatException($"Learn sitemap is not a complete <{root}> document.");
    }

    // The Graph sitemaps (graph_en-us_1.xml, ...) named in Learn's sitemap index.
    internal static IEnumerable<string> GraphSitemaps(string index) =>
        System.Text.RegularExpressions.Regex.Matches(index, @"<loc>(https://learn\.microsoft\.com/_sitemaps/graph_en-us_\d+\.xml)</loc>")
            .Select(match => match.Groups[1].Value);

    // API pages in a Graph sitemap, as (view, page); resources/ and other paths are not operations.
    internal static IEnumerable<(string View, string Page)> SitemapPages(string sitemap) =>
        System.Text.RegularExpressions.Regex.Matches(sitemap, @"<loc>https://learn\.microsoft\.com/en-us/graph/api/([A-Za-z0-9-]+)\?view=(graph-rest-[a-z0-9.]+)</loc>")
            .Select(match => (match.Groups[2].Value, match.Groups[1].Value));

    // API pages are the plain relative links; resources/ and absolute links are not operations.
    internal static IEnumerable<string> Pages(string toc)
    {
        var pages = new SortedSet<string>(StringComparer.Ordinal);
        void Walk(JsonElement items)
        {
            foreach (var item in items.EnumerateArray())
            {
                if (item.TryGetProperty("href", out var href) && href.GetString()?.Split('?')[0] is { } page
                    && page.Length > 0 && page.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
                    pages.Add(page);
                if (item.TryGetProperty("children", out var children)) Walk(children);
            }
        }
        using var document = JsonDocument.Parse(toc);
        Walk(document.RootElement.GetProperty("items"));
        return pages;
    }
}
