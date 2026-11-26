using FluentAssertions;

namespace LearnScraper.Tests;

// Ported from GraphLens's scraper and archive tests; the scraper here only fetches, paces, normalises and stores pages.
public class LearnScraperTests
{
    // Shaped like the Markdown Learn serves for an API page, without frontmatter.
    private const string ApiPage = """
        # Get user

        ## Permissions

        | Permission type | Least privileged permissions | Higher privileged permissions |
        | --- | --- | --- |
        | Delegated (work or school account) | User.Read.All | User.ReadWrite.All |
        | Application | Directory.Read.All | Directory.ReadWrite.All |

        ## HTTP request

        ```http
        GET /users/{id}
        ```

        ## Response
        """;

    [Fact]
    public void TableOfContentsYieldsOnlyOperationPages()
    {
        const string toc = """{ "items": [ { "href": "/graph/overview" }, { "children": [ { "href": "user-get?view=graph-rest-1.0" }, { "href": "resources/user" }, { "href": "https://example.invalid" } ] } ] }""";
        LearnScraper.Pages(toc).Should().Equal("user-get");
    }

    // Serves a v1.0 table of contents with the given pages (beta is empty), a sitemap index with one Graph sitemap that
    // lists SitemapPages (v1.0), and answers each page from `respond`, which gets the page name and how often it was
    // requested before. Pages in `hang` never answer.
    private sealed class LearnHandler(int pages, Func<string, int, HttpResponseMessage> respond, params string[] hang) : HttpMessageHandler
    {
        public readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> Calls = new();
        public string[] SitemapPages { get; init; } = [];
        public bool GraphSitemapListed { get; init; } = true;
        public System.Net.HttpStatusCode SitemapStatus { get; init; } = System.Net.HttpStatusCode.OK;
        public string? IndexBody { get; init; }
        public bool TruncateSitemap { get; init; }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            var page = uri.AbsolutePath.Split('/')[^1];
            if (page == "sitemapindex.xml")
                return new(System.Net.HttpStatusCode.OK) { Content = new StringContent(IndexBody ?? (GraphSitemapListed
                    ? "<sitemapindex><sitemap><loc>https://learn.microsoft.com/_sitemaps/graph_en-us_1.xml</loc></sitemap><sitemap><loc>https://learn.microsoft.com/_sitemaps/azure_en-us_1.xml</loc></sitemap></sitemapindex>"
                    : "<sitemapindex><sitemap><loc>https://learn.microsoft.com/_sitemaps/azure_en-us_1.xml</loc></sitemap></sitemapindex>")) };
            if (page == "graph_en-us_1.xml")
                return new(SitemapStatus) { Content = new StringContent("<urlset>" + string.Concat(SitemapPages.Select(p =>
                    $"<url><loc>https://learn.microsoft.com/en-us/graph/api/{p}?view=graph-rest-1.0</loc><lastmod>2024-12-23</lastmod></url>")) + (TruncateSitemap ? "" : "</urlset>")) };
            if (page == "toc.json")
            {
                var items = uri.Query.Contains("graph-rest-1.0") ? string.Join(",", Enumerable.Range(0, pages).Select(i => $$"""{ "href": "p{{i}}" }""")) : "";
                return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent($$"""{ "items": [{{items}}] }""") };
            }
            var seen = Calls.AddOrUpdate(page, 1, (_, count) => count + 1) - 1;
            if (hang.Contains(page)) await Task.Delay(Timeout.Infinite, cancellationToken);
            return respond(page, seen);
        }
    }

    private static HttpResponseMessage Markdown(string? body = null) => new(System.Net.HttpStatusCode.OK) { Content = new StringContent(body ?? ApiPage, System.Text.Encoding.UTF8, "text/markdown") };
    private static HttpResponseMessage Html() => new(System.Net.HttpStatusCode.OK) { Content = new StringContent("<html>Please wait</html>", System.Text.Encoding.UTF8, "text/html") };
    private static HttpResponseMessage Throttled() => new(System.Net.HttpStatusCode.TooManyRequests);

    // Keeps the scrape's warnings, so a test can count the blocks it reported.
    private sealed class Warnings : Microsoft.Extensions.Logging.ILogger<LearnScraper>
    {
        public readonly System.Collections.Concurrent.ConcurrentQueue<string> Lines = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel level) => level >= Microsoft.Extensions.Logging.LogLevel.Warning;
        public void Log<TState>(Microsoft.Extensions.Logging.LogLevel level, Microsoft.Extensions.Logging.EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { if (IsEnabled(level)) Lines.Enqueue(formatter(state, exception)); }
    }

    private static LearnScraper Fetcher(HttpMessageHandler handler, TimeSpan? budget = null, double rate = 1000, TimeSpan? blockWait = null,
        Microsoft.Extensions.Logging.ILogger<LearnScraper>? logger = null, string? pagesDir = null) =>
        new(new HttpClient(handler), logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<LearnScraper>.Instance,
            pagesDir ?? Directory.CreateTempSubdirectory().FullName, rate: rate, budget: budget, blockWait: blockWait ?? TimeSpan.Zero, backoff: TimeSpan.Zero);

    private static Task<ScrapeResult> Scrape(LearnHandler handler, TimeSpan? budget = null, CancellationToken ct = default) =>
        Fetcher(handler, budget).FetchAsync(ct);

    [Fact]
    public async Task PagesOnlyTheSitemapListsAreScrapedTooOnceEach()
    {
        // The sitemap adds "extra"; "P1" is the table of contents' p1 in other case, and resources/ is not an operation.
        var handler = new LearnHandler(2, (_, _) => Markdown()) { SitemapPages = ["extra", "P1", "resources/user"] };
        (await Scrape(handler)).Complete.Should().BeTrue();
        handler.Calls.Should().BeEquivalentTo(new Dictionary<string, int> { ["p0"] = 1, ["p1"] = 1, ["extra"] = 1 });
    }

    [Fact]
    public async Task ASitemapIndexWithoutAGraphSitemapFailsTheScrape()
    {
        // Its pages would otherwise be deleted from the archive.
        var result = await Scrape(new LearnHandler(2, (_, _) => Markdown()) { GraphSitemapListed = false });
        result.Complete.Should().BeFalse();
        result.Summary.Should().Be("Learn sitemap index lists no Graph sitemap.");
    }

    [Fact]
    public async Task AfterABlockTheRateIsHalvedAndWonBackPer50Pages()
    {
        // At 50 a second (20 ms apart) a block on the sixth call is waited out; the scrape resumes at 25 a second
        // (40 ms apart) and wins one request a second back per 50 pages read after the block.
        var calls = 0;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        TimeSpan? blockedAt = null;
        var starts = new System.Collections.Concurrent.ConcurrentQueue<TimeSpan>();
        var handler = new LearnHandler(120, (_, _) =>
        {
            if (Interlocked.Increment(ref calls) <= 5) return Markdown();
            lock (clock) blockedAt ??= clock.Elapsed;
            if (clock.Elapsed - blockedAt < TimeSpan.FromMilliseconds(100)) return Throttled();
            starts.Enqueue(clock.Elapsed);
            return Markdown();
        });
        var fetcher = Fetcher(handler, rate: 50, blockWait: TimeSpan.FromMilliseconds(300));
        (await fetcher.FetchAsync()).Complete.Should().BeTrue();
        var ordered = starts.Order().ToList();
        ordered.Zip(ordered.Skip(1), (a, b) => (b - a).TotalMilliseconds).Take(10).Average().Should().BeGreaterThan(32, "the rate is halved right after the block");
        fetcher.CurrentRate.Should().Be(25 + starts.Count / 50, "one request a second comes back per 50 pages read");
    }

    [Fact]
    public async Task AGraphSitemapThatCannotBeReadFailsTheScrape()
    {
        var result = await Scrape(new LearnHandler(2, (_, _) => Markdown()) { SitemapStatus = System.Net.HttpStatusCode.ServiceUnavailable });
        result.Complete.Should().BeFalse();
        result.Summary.Should().Be("Learn sitemap https://learn.microsoft.com/_sitemaps/graph_en-us_1.xml: HTTP 503");
    }

    [Fact]
    public async Task ATruncatedOrNonXmlSitemapFailsTheScrape()
    {
        // A cut-off sitemap still holds complete <loc> entries, and a challenge page holds none; both would drop pages.
        var truncated = await Scrape(new LearnHandler(2, (_, _) => Markdown()) { SitemapPages = ["extra"], TruncateSitemap = true });
        truncated.Complete.Should().BeFalse();
        truncated.Summary.Should().Be("Learn sitemap is not a complete <urlset> document.");
        var challenge = await Scrape(new LearnHandler(2, (_, _) => Markdown())
            { IndexBody = "<html><body><loc>https://learn.microsoft.com/_sitemaps/graph_en-us_1.xml</loc></body></html>" });
        challenge.Summary.Should().Be("Learn sitemap is not a complete <sitemapindex> document.");
    }

    [Fact]
    public async Task TheDeadlineCountsARefusedPageAsThrottled()
    {
        // p0 never answers; p1 is refused and set aside for the 1-minute block wait, which the 300 ms deadline cuts short.
        var handler = new LearnHandler(2, (page, _) => page == "p1" ? Throttled() : Markdown(), "p0");
        var result = await Fetcher(handler, TimeSpan.FromMilliseconds(300), blockWait: TimeSpan.FromMinutes(1)).FetchAsync();
        result.Summary.Should().Be("2 of 2 Learn pages failed (HTTP 429×1, deadline×1).");
    }

    [Fact]
    public async Task ServerErrorsAndNonMarkdownPagesAreRetried()
    {
        // A 503 and an HTML page (an error or challenge page) are retried: three failures, then the fourth attempt reads the page.
        var handler = new LearnHandler(2, (page, seen) => seen >= 3 ? Markdown() : page == "p0" ? new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable) : Html());
        var result = await Scrape(handler);
        result.Complete.Should().BeTrue(result.Summary);
        handler.Calls.Should().BeEquivalentTo(new Dictionary<string, int> { ["p0"] = 4, ["p1"] = 4 });
    }

    [Fact]
    public async Task ABlockIsWaitedOutOnceAndTheRefusedPagesAreReadAfterIt()
    {
        // Like Learn, a block starts at a call (the sixth) and lasts a while (100 ms) for every request; the scrape waits
        // 300 ms once and then reads every page. A refused page is requested again only once, not retried into the block.
        var calls = 0;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        TimeSpan? blockedAt = null;
        var handler = new LearnHandler(30, (_, _) =>
        {
            if (Interlocked.Increment(ref calls) <= 5) return Markdown();
            lock (clock) blockedAt ??= clock.Elapsed;
            return clock.Elapsed - blockedAt < TimeSpan.FromMilliseconds(100) ? Throttled() : Markdown();
        });
        var result = await Fetcher(handler, blockWait: TimeSpan.FromMilliseconds(300)).FetchAsync();
        result.Complete.Should().BeTrue(result.Summary);
        handler.Calls.Values.Should().OnlyContain(count => count <= 2);
        calls.Should().BeLessThanOrEqualTo(30 + 8);
    }

    [Fact]
    public async Task ASecondBlockStopsTheScrapeWithoutHammeringLearn()
    {
        // 15 October 2026: Learn blocked the IP after about 1,700 requests and kept refusing. The scrape waits once, sees
        // the block again and stops, with at most one round of in-flight requests per block on top of the 1,700.
        var calls = 0;
        var handler = new LearnHandler(2000, (_, _) => Interlocked.Increment(ref calls) > 1700 ? Throttled() : Markdown());
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var warnings = new Warnings();
        var result = await Fetcher(handler, logger: warnings).FetchAsync();
        warnings.Lines.Should().HaveCount(2, "one block is waited out, the second stops the scrape: no third round");
        clock.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(30));
        result.Complete.Should().BeFalse();
        result.Summary.Should().MatchRegex(@"^\d+ of 2000 Learn pages failed \(HTTP 429×\d+\)\.$");
        calls.Should().BeLessThanOrEqualTo(1700 + 2 * 8);
    }

    // Answers the table of contents only after a delay, a stall before the pages start.
    private sealed class SlowTableOfContents(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("toc.json", StringComparison.Ordinal)) await Task.Delay(300, cancellationToken);
            return await base.SendAsync(request, cancellationToken);
        }
    }

    // Holds one page's thread after the pacer released it, as a busy CI runner or a GC pause does.
    private sealed class HeldPage(HttpMessageHandler inner, string page, TimeSpan hold) : DelegatingHandler(inner)
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("/" + page, StringComparison.Ordinal)) Thread.Sleep(hold);
            return base.SendAsync(request, cancellationToken);
        }
    }

    [Fact]
    public async Task RequestsAreSpacedAtTheRateEvenInParallelAndAfterAStall()
    {
        // Eight requests may be in flight, but they start at least one spacing (20 ms at 50 a second) apart, also right
        // after the 300 ms stall on the table of contents: a pacer that caught up would send a burst there.
        var starts = new System.Collections.Concurrent.ConcurrentQueue<TimeSpan>();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var handler = new LearnHandler(20, (_, _) => { starts.Enqueue(clock.Elapsed); return Markdown(); });
        var held = new HeldPage(handler, "p5", TimeSpan.FromMilliseconds(25));
        (await Fetcher(new SlowTableOfContents(held), rate: 50).FetchAsync()).Complete.Should().BeTrue();
        var ordered = starts.Order().ToList();
        // A request held after its slot lands next to the following one, so the smallest gap proves nothing: the CI failures of
        // 2026-10-19 and 10-22 (0.44 ms and 6 ms) fit that, and an instrumented pacer kept 19 ms or more while this hold gave 5 ms.
        // A catch-up burst sends nearly every request about 0 ms apart: at most a quarter of the gaps may be under half the spacing.
        ordered.Zip(ordered.Skip(1), (a, b) => b - a).Count(gap => gap < TimeSpan.FromMilliseconds(10)).Should().BeLessThan(ordered.Count / 4);
    }

    [Fact]
    public async Task PagesStillFailingFailTheScrapeWithTheReasons()
    {
        // Pages still missing after the retries and one block wait fail the whole scrape, so no missing page is deleted from the archive.
        var handler = new LearnHandler(4, (page, _) => page switch { "p0" or "p1" => Throttled(), "p2" => Html(), _ => Markdown() });
        var result = await Fetcher(handler, rate: 5).FetchAsync();
        result.Complete.Should().BeFalse();
        result.Summary.Should().Be("3 of 4 Learn pages failed (HTTP 429×2, media text/html×1).");
    }

    [Fact]
    public async Task TheDeadlineStopsInFlightRequestsAndCountsThem()
    {
        // A page that never answers is cut off by the scrape's deadline, not by the job timeout, and counted as unfinished.
        var handler = new LearnHandler(3, (_, _) => Markdown(), "p1");
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var result = await Scrape(handler, TimeSpan.FromMilliseconds(300));
        clock.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(10));
        result.Complete.Should().BeFalse();
        result.Summary.Should().Be("1 of 3 Learn pages failed (deadline×1).");
    }

    private sealed class TimingOutHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout of 180 seconds elapsing.", new TimeoutException());
    }

    [Fact]
    public async Task AnHttpClientTimeoutIsNotReportedAsTheScrapeDeadline()
    {
        // The client's 3-minute timeout is a different cause than the 75-minute scrape deadline, and the summary must say so.
        var result = await Fetcher(new TimingOutHandler()).FetchAsync();
        result.Complete.Should().BeFalse();
        result.Summary.Should().Contain("HttpClient.Timeout").And.NotContain("within");
    }

    [Fact]
    public async Task CallerCancellationStillPropagates()
    {
        // Only the scrape's own deadline becomes a failed scrape; a cancelled run stays cancelled.
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var act = () => Scrape(new LearnHandler(1, (_, _) => Markdown()), ct: cancelled.Token);
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    // Shaped like a real Learn page: CRLF, the full frontmatter, and an example tab group with HTTP and two SDK tabs.
    private static string ServedPage() => (
        "---\nlayout: Conceptual\ntitle: Get user\nms.date: 2024-12-23T00:00:00.0000000Z\nword_count: 2960\n" +
        "updated_at: 2025-07-23T10:06:00.0000000Z\ngit_commit_id: 82d0912\n---\n" + ApiPage +
        "\n\n## Examples\n\n#### Request\n\n# [HTTP](#tab/http)\n```http\nGET https://graph.microsoft.com/v1.0/users/1\n```\n\n" +
        "# [C#](#tab/csharp)\n```csharp\nvar result = await graphClient.Users[\"1\"].GetAsync();\n```\n\n" +
        "# [Go](#tab/go)\n```go\n// Current major version is $v1.*\n```\n\n---\n\n#### Response\n").Replace("\n", "\r\n");

    [Fact]
    public void TheArchiveKeepsTheDatingKeysAndTheHttpTabAndDropsSdkSnippets()
    {
        var stored = LearnPageArchive.Normalise(ServedPage());
        stored.Should().StartWith("---\nms.date: 2024-12-23T00:00:00.0000000Z\nupdated_at: 2025-07-23T10:06:00.0000000Z\ngit_commit_id: 82d0912\n---\n")
            .And.NotContain("\r").And.NotContain("word_count").And.NotContain("graphClient").And.NotContain("#tab/go")
            .And.Contain("# [HTTP](#tab/http)\n```http\nGET https://graph.microsoft.com/v1.0/users/1").And.Contain("---\n\n#### Response");
        stored.Should().Contain("## Permissions\n").And.Contain("## HTTP request\n");
        LearnPageArchive.Normalise(stored).Should().Be(stored);
    }

    [Fact]
    public void TheArchiveMirrorsACompleteScrapeAndLeavesOtherFilesAlone()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        File.WriteAllText(Path.Combine(dir, "README.md"), "about");
        Directory.CreateDirectory(Path.Combine(dir, "beta"));
        File.WriteAllText(Path.Combine(dir, "beta", "gone.md"), "old");
        File.WriteAllText(Path.Combine(dir, "beta", "same.md"), "kept");

        LearnPageArchive.Write(dir, [new("beta", "same", "kept"), new("v1.0", "user-get", "new")]).Should().Be(1);
        File.Exists(Path.Combine(dir, "beta", "gone.md")).Should().BeFalse();
        File.ReadAllText(Path.Combine(dir, "beta", "same.md")).Should().Be("kept");
        File.ReadAllText(Path.Combine(dir, "v1.0", "user-get.md")).Should().Be("new");
        File.ReadAllText(Path.Combine(dir, "README.md")).Should().Be("about");
        Directory.Exists($"{dir}.next").Should().BeFalse();
        Directory.Exists($"{dir}.previous").Should().BeFalse();
        // Page names come from Learn and become paths.
        FluentActions.Invoking(() => LearnPageArchive.Write(dir, [new("beta", "../escape", "x")])).Should().Throw<ArgumentException>();
        FluentActions.Invoking(() => LearnPageArchive.Write(dir, [new("v2", "page", "x")])).Should().Throw<ArgumentException>();
        // Checked before writing: a bad name further on leaves the archive untouched.
        FluentActions.Invoking(() => LearnPageArchive.Write(dir, [new("v1.0", "user-get", "changed"), new("beta", "a/b", "x")])).Should().Throw<ArgumentException>();
        File.ReadAllText(Path.Combine(dir, "v1.0", "user-get.md")).Should().Be("new");
    }

    [Fact]
    public void AFailureWhileWritingTheNightLeavesTheArchiveAsItWas()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        LearnPageArchive.Write(dir, [new("v1.0", "user-get", "last night"), new("beta", "user-get", "last night")]);
        // A file where the staging folder goes makes writing the new night fail before anything is swapped in.
        File.WriteAllText($"{dir}.next", "in the way");

        FluentActions.Invoking(() => LearnPageArchive.Write(dir, [new("v1.0", "user-get", "tonight")])).Should().Throw<IOException>();
        File.ReadAllText(Path.Combine(dir, "v1.0", "user-get.md")).Should().Be("last night");
        File.ReadAllText(Path.Combine(dir, "beta", "user-get.md")).Should().Be("last night");
    }

    [Fact]
    public void AFailureDuringTheSwapMovesThePreviousFoldersBack()
    {
        if (OperatingSystem.IsWindows()) return;
        var dir = Directory.CreateTempSubdirectory().FullName;
        LearnPageArchive.Write(dir, [new("v1.0", "user-get", "last night"), new("beta", "user-get", "last night")]);
        // A folder without write permission cannot move to another parent: v1.0 is swapped in, then moving beta aside fails.
        var beta = Path.Combine(dir, "beta");
        File.SetUnixFileMode(beta, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        try
        {
            FluentActions.Invoking(() => LearnPageArchive.Write(dir, [new("v1.0", "user-get", "tonight"), new("beta", "user-get", "tonight")]))
                .Should().Throw<Exception>().Which.Should().Match(ex => ex is IOException || ex is UnauthorizedAccessException);
            File.ReadAllText(Path.Combine(dir, "v1.0", "user-get.md")).Should().Be("last night");
            File.ReadAllText(Path.Combine(beta, "user-get.md")).Should().Be("last night");
        }
        finally { File.SetUnixFileMode(beta, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute); }
    }

    [Fact]
    public async Task AReusedFetcherArchivesOnlyItsOwnScrape()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        // p1 is gone (404) on the second scrape, so the second archive must not keep it from the first. Ten pages keep the
        // second scrape above the 90% floor.
        var handler = new LearnHandler(10, (page, seen) => page == "p1" && seen > 0 ? new HttpResponseMessage(System.Net.HttpStatusCode.NotFound) : Markdown(ServedPage()));
        var fetcher = Fetcher(handler, pagesDir: dir);
        (await fetcher.FetchAsync()).Complete.Should().BeTrue();
        (await fetcher.FetchAsync()).Complete.Should().BeTrue();
        Directory.GetFiles(Path.Combine(dir, "v1.0")).Select(Path.GetFileName).Should().HaveCount(9).And.NotContain("p1.md");
    }

    [Fact]
    public async Task ACompleteScrapeStoresEveryPageNormalisedAndStampsIt()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        var handler = new LearnHandler(2, (_, _) => Markdown(ServedPage()));
        var result = await Fetcher(handler, pagesDir: dir).FetchAsync();

        result.Complete.Should().BeTrue(result.Summary);
        result.Summary.Should().Be("2 Learn pages stored, 2 changed.");
        Directory.GetFiles(Path.Combine(dir, "v1.0")).Select(Path.GetFileName).Should().BeEquivalentTo("p0.md", "p1.md");
        File.ReadAllText(Path.Combine(dir, "v1.0", "p0.md")).Should().Be(LearnPageArchive.Normalise(ServedPage()));
        var stamp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "SCRAPE.json"))).RootElement.GetProperty("pages");
        stamp.GetProperty("v1.0").GetInt32().Should().Be(2);
        stamp.GetProperty("beta").GetInt32().Should().Be(0);
    }

    [Fact]
    public async Task APageOverTheSizeCapFailsTheScrapeWithTheReason()
    {
        // GraphLens refuses a stored page over MaxPageBytes, so the scrape fails here with the reason rather than commit it.
        // The cap counts UTF-8 bytes: 500,001 two-byte characters are over it, 1,000,000 one-byte characters are not.
        var over = ApiPage + new string('é', 500_001);
        var handler = new LearnHandler(3, (page, _) => Markdown(page == "p1" ? over : null));
        var result = await Scrape(handler);
        result.Complete.Should().BeFalse();
        result.Summary.Should().Be("1 of 3 Learn pages failed (over 1000000 bytes×1).");
        (await Scrape(new LearnHandler(1, (_, _) => Markdown(new string('a', (int)LearnPageArchive.MaxPageBytes))))).Complete.Should().BeTrue();
    }

    [Fact]
    public async Task AScrapeStoringUnder90PercentOfTheListedPagesFailsAndKeepsTheArchive()
    {
        // Learn answering 404 for most pages must not wipe the archive: one 404 in ten still stores 90%, two do not.
        var dir = Directory.CreateTempSubdirectory().FullName;
        HttpResponseMessage Gone() => new(System.Net.HttpStatusCode.NotFound);
        (await Fetcher(new LearnHandler(10, (page, _) => page == "p0" ? Gone() : Markdown()), pagesDir: dir).FetchAsync()).Complete.Should().BeTrue();
        var stamp = File.ReadAllBytes(Path.Combine(dir, "SCRAPE.json"));

        var result = await Fetcher(new LearnHandler(10, (page, _) => page is "p0" or "p1" ? Gone() : Markdown()), pagesDir: dir).FetchAsync();
        result.Complete.Should().BeFalse();
        result.Summary.Should().Be("Only 8 of 10 listed Learn pages stored, the rest answered 404; at least 90% are needed.");
        Directory.GetFiles(Path.Combine(dir, "v1.0")).Should().HaveCount(9);
        File.ReadAllBytes(Path.Combine(dir, "SCRAPE.json")).Should().Equal(stamp);
        (await Fetcher(new LearnHandler(10, (_, _) => Gone())).FetchAsync()).Complete.Should().BeFalse();
    }

    [Fact]
    public async Task AnArchiveThatCannotBeWrittenFailsTheScrapeAndKeepsTheStamp()
    {
        // The archive is this repository's only output, so a write failure must fail the run rather than be logged away.
        var dir = Directory.CreateTempSubdirectory().FullName;
        File.WriteAllText(Path.Combine(dir, "SCRAPE.json"), "last night");
        var before = File.ReadAllBytes(Path.Combine(dir, "SCRAPE.json"));
        // A file where the staging folder goes makes Write throw before anything is swapped in.
        File.WriteAllText($"{dir}.next", "in the way");

        var result = await Fetcher(new LearnHandler(2, (_, _) => Markdown()), pagesDir: dir).FetchAsync();
        result.Complete.Should().BeFalse();
        File.ReadAllBytes(Path.Combine(dir, "SCRAPE.json")).Should().Equal(before);
    }

    [Fact]
    public async Task AFailedScrapeLeavesTheArchiveAndTheStampAsTheyWere()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        Directory.CreateDirectory(Path.Combine(dir, "v1.0"));
        File.WriteAllText(Path.Combine(dir, "v1.0", "p0.md"), "last night");
        File.WriteAllText(Path.Combine(dir, "SCRAPE.json"), "last night");

        (await Fetcher(new LearnHandler(2, (page, _) => page == "p1" ? Html() : Markdown()), pagesDir: dir).FetchAsync()).Complete.Should().BeFalse();
        Directory.GetFiles(Path.Combine(dir, "v1.0")).Should().ContainSingle();
        File.ReadAllText(Path.Combine(dir, "v1.0", "p0.md")).Should().Be("last night");
        File.ReadAllText(Path.Combine(dir, "SCRAPE.json")).Should().Be("last night");
    }

    [Fact]
    public void StampCountsMatchTheWrittenFiles()
    {
        // The stamp counts the files the swap left on disk, which is what GraphLens compares, so a stale or extra file shows.
        var dir = Directory.CreateTempSubdirectory().FullName;
        LearnPageArchive.Write(dir, [new("v1.0", "a", "x"), new("v1.0", "b", "x"), new("beta", "c", "x")]);
        var at = new DateTimeOffset(2026, 11, 26, 1, 10, 0, TimeSpan.Zero);
        LearnPageArchive.WriteStamp(dir, at);

        var stamp = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "SCRAPE.json"))).RootElement;
        stamp.GetProperty("format").GetInt32().Should().Be(1);
        stamp.GetProperty("completedAt").GetDateTimeOffset().Should().Be(at);
        stamp.GetProperty("pages").GetProperty("v1.0").GetInt32().Should().Be(Directory.GetFiles(Path.Combine(dir, "v1.0"), "*.md").Length).And.Be(2);
        stamp.GetProperty("pages").GetProperty("beta").GetInt32().Should().Be(1);
        File.Exists(Path.Combine(dir, "SCRAPE.json.tmp")).Should().BeFalse();
        // Write leaves the stamp alone; only WriteStamp replaces it.
        LearnPageArchive.Write(dir, [new("v1.0", "a", "x")]);
        File.Exists(Path.Combine(dir, "SCRAPE.json")).Should().BeTrue();
    }

    [Fact]
    public void NormaliseTurnsTheRawFixtureIntoTheNormalisedOne()
    {
        // GraphLens holds the same pair and checks that its parser reads both alike: if either side's Normalise drifts,
        // one of the two tests fails.
        var fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures", "normalise");
        LearnPageArchive.Normalise(File.ReadAllText(Path.Combine(fixtures, "raw.md"))).Should().Be(File.ReadAllText(Path.Combine(fixtures, "normalised.md")));
    }
}
