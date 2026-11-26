using Microsoft.Extensions.Logging;

// Usage: LearnScraper <pages-dir>. Exits 0 only when every page was read and the archive and its stamp were written,
// so the workflow's commit step is never reached with a partial night.
using var logs = LoggerFactory.Create(builder => builder.AddSimpleConsole(options => { options.SingleLine = true; options.TimestampFormat = "HH:mm:ss "; }));
using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(3), MaxResponseContentBufferSize = 256L * 1024 * 1024 };
var logger = logs.CreateLogger<LearnScraper.LearnScraper>();
var result = await new LearnScraper.LearnScraper(httpClient, logger, pagesDir: args[0]).FetchAsync();
logger.Log(result.Complete ? LogLevel.Information : LogLevel.Error, "{Summary}", result.Summary);
return result.Complete ? 0 : 1;
