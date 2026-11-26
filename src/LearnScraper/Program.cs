using System.Net;
using Microsoft.Extensions.Logging;

// Usage: LearnScraper <learn-pages directory>. Exits 0 only when every page was read and the archive and its stamp were
// written, so the workflow's commit step is never reached with a partial night.
if (args.Length != 1) { Console.Error.WriteLine("Usage: LearnScraper <learn-pages directory>"); return 2; }
using var logs = LoggerFactory.Create(builder => builder.AddSimpleConsole(options => { options.SingleLine = true; options.TimestampFormat = "HH:mm:ss "; }));
// Compressed responses are politer to Learn; the content is identical once decompressed.
using var httpClient = new HttpClient(new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.All })
    { Timeout = TimeSpan.FromMinutes(3), MaxResponseContentBufferSize = 256L * 1024 * 1024 };
var logger = logs.CreateLogger<LearnScraper.LearnScraper>();
var result = await new LearnScraper.LearnScraper(httpClient, logger, pagesDir: args[0]).FetchAsync();
logger.Log(result.Complete ? LogLevel.Information : LogLevel.Error, "{Summary}", result.Summary);
return result.Complete ? 0 : 1;
