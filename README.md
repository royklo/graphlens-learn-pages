# graphlens-learn-pages

An unofficial nightly mirror of the Microsoft Graph API reference pages on Microsoft Learn, stored as normalised Markdown so that git shows, page by page, what changed and when.

[GraphLens](https://graphlens.rksolutions.nl) reads this repository each night. It is not affiliated with, endorsed by or supported by Microsoft.

## What is here

- `learn-pages/<version>/<page>.md`: one file per Graph API page Learn lists for `v1.0` and `beta`, in its tables of contents or its Graph sitemaps.
- `learn-pages/SCRAPE.json`: the stamp of the last complete scrape.
- `src/LearnScraper/`: the scraper. It fetches each page's Markdown form at about six requests a second, waits out one block by Learn, and writes nothing unless every listed page was read, none is over 1,000,000 bytes, and at least 90% of them exist (a night of 404s would otherwise empty the archive).
- `.github/workflows/scrape.yml`: runs the scraper every night at 00:15 UTC and commits the pages.

### SCRAPE.json

An example (the counts are illustrative):

```json
{
  "format": 1,
  "completedAt": "2026-11-26T01:08:42.1234567+00:00",
  "pages": { "v1.0": 5291, "beta": 6630 }
}
```

The stamp is written only after a scrape in which every listed page was read and the whole night was swapped into `learn-pages/`, never partly. `completedAt` is when it finished, and `pages` counts the files on disk per version. A night that is not complete changes nothing and is not committed, so the folders and the stamp always describe the same complete scrape. GraphLens trusts the pages only when the stamp is recent and its counts match the files.

### How pages are normalised

Pages are stored with LF line endings, the front matter cut to its dating keys (`ms.date`, `updated_at`, `git_commit_id`), and the SDK snippet tabs (C#, JavaScript, Go and the rest) removed. The HTTP tab and the rest of the text stay as Learn serves them.

## Attribution and licences

The pages in `learn-pages/` are text from the Microsoft Graph documentation, as published in the [Microsoft Graph API reference on Microsoft Learn](https://learn.microsoft.com/graph/api/overview) from its source repository [microsoftgraph/microsoft-graph-docs-contrib](https://github.com/microsoftgraph/microsoft-graph-docs-contrib), © Microsoft, licensed under [Creative Commons Attribution 4.0 International (CC BY 4.0)](https://creativecommons.org/licenses/by/4.0/). They have been modified: converted from the pages Learn serves to normalised Markdown, with the front matter cut to its dating keys and the SDK snippet tabs removed. This copy is unofficial, and nothing here implies that Microsoft endorses this repository or GraphLens.

The HTTP request examples that remain in the pages come from the same source's code, licensed under the MIT licence:

```text
The MIT License (MIT)
Copyright (c) Microsoft Corporation

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and
associated documentation files (the "Software"), to deal in the Software without restriction,
including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense,
and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial
portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT
NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

Microsoft, Microsoft Graph and Microsoft Learn are named here only to say where the text comes from.

The [LICENSE](LICENSE) file (MIT, © Roy Klooster) covers this repository's own code only: the scraper, its tests and the workflows. It does not cover `learn-pages/`, which stays under the licences above.

## Issues and pull requests

The page text is Microsoft's. A mistake in it belongs on the page itself on Microsoft Learn (its feedback links) or in [microsoftgraph/microsoft-graph-docs-contrib](https://github.com/microsoftgraph/microsoft-graph-docs-contrib), not here: any change to `learn-pages/` would be overwritten the next night. Issues and pull requests here are for the scraper and the workflows.

## Run the tests

```bash
dotnet test
```

The tests use a fake HTTP handler and never call Learn. A real scrape (`dotnet run --project src/LearnScraper -- learn-pages`) makes about 12,000 requests to Learn; leave that to the nightly workflow.
