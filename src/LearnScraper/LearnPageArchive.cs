using System.Text.Json;

namespace LearnScraper;

// One Learn API page as stored: its Graph version, its page name and its normalised Markdown.
public record LearnPage(string Version, string Page, string Markdown);

// Keeps the Markdown of every Learn API page the scrape read as <dir>/<version>/<page>.md, so git shows per page what
// Microsoft changed and when. Pages are stored normalised: LF line endings, the frontmatter cut to its dating keys, and
// the SDK snippet tabs dropped (the HTTP tab stays). Measured 2026-10-19, the snippets were 41% of the 148 MB and one SDK
// release rewrites them on thousands of pages at once. GraphLens checks a replay against this exact normalisation, so
// Normalise must stay byte for byte the same as GraphLens's own copy (the normalise fixture pair guards it on both sides).
public static class LearnPageArchive
{
    public static readonly string[] Versions = ["v1.0", "beta"];
    private static readonly string[] DatingKeys = ["ms.date:", "updated_at:", "git_commit_id:"];
    private static readonly string[] SectionHeadings = ["## ", "### ", "#### "];

    public static string Normalise(string markdown)
    {
        var lines = markdown.Replace("\r", "").Split('\n');
        var kept = new List<string>(lines.Length);
        var start = 0;
        if (lines[0] == "---" && Array.IndexOf(lines, "---", 1) is var end and > 0)
        {
            kept.Add("---");
            kept.AddRange(lines[1..end].Where(line => DatingKeys.Any(key => line.StartsWith(key, StringComparison.Ordinal))));
            kept.Add("---");
            start = end + 1;
        }
        // A tab opens with "# [C#](#tab/csharp)" and ends at the next tab, the "---" closing its group, or a section heading.
        var skipping = false;
        foreach (var line in lines[start..])
        {
            if (TabName(line) is { } tab) skipping = tab != "http";
            else if (line == "---" || SectionHeadings.Any(heading => line.StartsWith(heading, StringComparison.Ordinal))) skipping = false;
            if (!skipping) kept.Add(line);
        }
        return string.Join('\n', kept);
    }

    private static string? TabName(string line) =>
        line.StartsWith("# [", StringComparison.Ordinal) && line.EndsWith(')') && line.IndexOf("](#tab/", StringComparison.Ordinal) is var at and > 0
            ? line[(at + "](#tab/".Length)..^1] : null;

    // Page names come from Learn and become file names, so only these characters and a sane length are admitted.
    public static bool IsPageName(string page) => page.Length is > 0 and <= 200 && page.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');

    // The same cap GraphLens puts on a stored page: the largest real page was 119 KB on 2026-11-26, so anything far larger
    // is not a Learn page.
    public const long MaxPageBytes = 1_000_000;

    // Mirrors one complete scrape, so a page it lacks is deleted: only ever pass a complete scrape. The night is written
    // whole into <dir>.next and swapped in per version folder. A failure while writing leaves the archive as it was, and a
    // failure during the swap moves the previous folders back, so a data commit never mixes two nights. Other files (the
    // stamp) are left alone. Returns how many pages differ from the stored copies.
    // ponytail: a process killed between the two moves of one version leaves that folder missing until the next night.
    public static int Write(string dir, IEnumerable<LearnPage> pages)
    {
        // Page names come from Learn; LearnScraper already admits only these characters, and a path is no place to trust them.
        var all = pages.ToList();
        if (all.FirstOrDefault(page => !Versions.Contains(page.Version) || !IsPageName(page.Page)) is { } bad)
            throw new ArgumentException($"Not a Learn page name: {bad.Version}/{bad.Page}.");
        var root = Path.GetFullPath(dir).TrimEnd(Path.DirectorySeparatorChar);
        // Siblings of the archive, so `git add <dir>` never picks up a leftover.
        string next = $"{root}.next", previous = $"{root}.previous";
        Remove(next);
        Remove(previous);
        var changed = 0;
        foreach (var page in all)
        {
            var staged = Path.Combine(next, page.Version, $"{page.Page}.md");
            Directory.CreateDirectory(Path.GetDirectoryName(staged)!);
            File.WriteAllText(staged, page.Markdown);
            var stored = Path.Combine(root, page.Version, $"{page.Page}.md");
            if (!File.Exists(stored) || File.ReadAllText(stored) != page.Markdown) changed++;
        }
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(previous);
        var swapped = new List<string>();
        try
        {
            foreach (var version in Versions)
            {
                var live = Path.Combine(root, version);
                if (Directory.Exists(live)) Directory.Move(live, Path.Combine(previous, version));
                swapped.Add(version);
                if (Directory.Exists(Path.Combine(next, version))) Directory.Move(Path.Combine(next, version), live);
            }
        }
        catch
        {
            foreach (var version in swapped)
            {
                var live = Path.Combine(root, version);
                Remove(live);
                if (Directory.Exists(Path.Combine(previous, version))) Directory.Move(Path.Combine(previous, version), live);
            }
            throw;
        }
        Remove(next);
        Remove(previous);
        return changed;
    }

    private static void Remove(string folder)
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
    }

    // SCRAPE.json says the folders beside it hold one complete scrape, finished at completedAt. It is written only after
    // Write returned, and atomically, so it never describes a night that was not swapped in whole. It counts the files on
    // disk rather than the pages passed in, because that is what GraphLens compares against.
    public static void WriteStamp(string dir, DateTimeOffset completedAt)
    {
        var stamp = new { format = 1, completedAt, pages = Versions.ToDictionary(v => v, v => Directory.Exists(Path.Combine(dir, v)) ? Directory.GetFiles(Path.Combine(dir, v), "*.md").Length : 0) };
        var path = Path.Combine(dir, "SCRAPE.json");
        File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(stamp, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        File.Move(path + ".tmp", path, overwrite: true);
    }
}
