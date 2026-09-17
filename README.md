<div align="center">

# 🏭 EU Establishments Scraper

**Download the European Union's TRACES-NT directory of approved food establishments as a CSV — from a single C# file.**

[![License: AGPL-3.0](https://img.shields.io/badge/License-AGPL--3.0-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/Language-C%23-239120.svg)](#)
[![PRs Welcome](https://img.shields.io/badge/PRs-Welcome-brightgreen.svg)](https://github.com/orgs/openfoodfacts/discussions)

<p align="center">
  <img src="https://static.openfoodfacts.org/images/misc/openfoodfacts-logo-en-178x150.png" alt="Open Food Facts" width="200">
</p>

</div>

---

## 🍇 What is this?

This is a **single-file .NET 11 application** that crawls the European Commission's
[TRACES-NT establishment directory](https://webgate.ec.europa.eu/tracesnt/directory/listing/establishment/)
and exports **every approved food, feed, and animal by-product establishment** into one
CSV file — ready to be imported, queried, or combined with other open data.

It is built and maintained by the **Open Food Facts** community as part of our effort to
make food-chain transparency data open and freely reusable.

### Features

- 🚀 **Zero setup** — one `.cs` file, run it directly with the .NET SDK, no project file.
- 🌍 **Whole-world crawl** — by default it scrapes every country known to .NET; narrow it
  down with country codes when you only need a subset.
- 📄 **Clean CSV output** — country, classification, approval number, name, address.
- 🐢 **Polite by default** — 1 request/second token-bucket rate limiter, automatic retries
  and circuit-breaking via .NET's standard resilience handler.
- 📈 **Observable** — OpenTelemetry logging/tracing/metrics built in, with optional OTLP export.
- ♻️ **Streaming** — records are written as they arrive; no giant in-memory dataset.

## 🔎 Data source

| | |
|---|---|
| **Service** | EU **TRACES-NT** (Trade Control and Expert System) |
| **Directory** | <https://webgate.ec.europa.eu/tracesnt/directory/listing/establishment/> |
| **Listings** | `publication?countryCode={XX}` |
| **Establishments** | `publication/establishments/{XX}/{SECTION}?max=1000&offset={n}&sort=name.value` |

The scraper first fetches the classification sections (e.g. `FAT`, `ASC-DCF`) available
for each country, then pages through up to 1000 establishments per section until it has
seen them all.

## ✅ Requirements

- **.NET SDK 11** (see [`global.json`](global.json) — SDK `11.0.100-rc.1`+)
- Internet access to `webgate.ec.europa.eu`

Check your version:

```bash
dotnet --version
```

## 🚀 Usage

`scrape.cs` is an executable **file-based app** (C# file apps). Run it directly:

```bash
./scrape.cs
```

> The file has a Unix shebang (`#!/usr/bin/env -S dotnet --`), so on Linux/macOS you can
> execute it like a script. On first run .NET restores the NuGet packages and may take a
> moment to start.

You can also invoke it through the SDK explicitly:

```bash
dotnet -- scrape.cs
```

This scrapes **every country** by default and writes the result to the file given by the
`Scraper:OutputFilePath` option, which is **required**.

### ⚙️ Configuration

Because the app uses the standard .NET configuration system, every option can be supplied
**as an environment variable, a command-line argument, or an `appsettings.json` file** —
whatever suits you.

**1. Environment variable** (works with the shebang):

```bash
SCRAPER__OUTPUTFILEPATH=test.csv ./scrape.cs
```

**2. Command-line arguments** (standard .NET command-line parser):

```bash
./scrape.cs --Scraper:OutputFilePath=test.csv --Scraper:CountryCodes:0=BE --Scraper:CountryCodes:1=FR
```

**3. `appsettings.json`** in the working directory:

```json
{
  "Scraper": {
    "OutputFilePath": "test.csv",
    "CountryCodes": ["BE", "FR"]
  }
}
```

### 📋 Option reference

| Option | Environment variable | Command-line | Required | Default |
|---|---|---|---|---|
| Output file path | `SCRAPER__OUTPUTFILEPATH` | `--Scraper:OutputFilePath=` | ✅ yes | — |
| ISO country codes | `SCRAPER__COUNTRYCODES__0=` … | `--Scraper:CountryCodes:0=` … | no | all countries |

> **⚠️ Country codes are a collection.** With .NET configuration binding, a single
> comma-separated value like `SCRAPER__COUNTRYCODES=BE,FR` is **not** split automatically —
> use one `__0`, `__1`, … (or `:0`, `:1` on the CLI) entry per country code.

**Examples**

Scrape a single country into a specific file:

```bash
SCRAPER__OUTPUTFILEPATH=belgium.csv SCRAPER__COUNTRYCODES__0=BE ./scrape.cs
```

Scrape several countries via the command line:

```bash
dotnet -- scrape.cs --Scraper:OutputFilePath=eu.csv --Scraper:CountryCodes:0=DE --Scraper:CountryCodes:1=FR --Scraper:CountryCodes:2=IT
```

## 📊 Output format

CSV with a header row; fields separated with commas and quoted when needed. Rows are
streamed to the file as they are fetched.

| Column | Example | Description |
|---|---|---|
| `CountryCode` | `BE` | ISO 3166-1 alpha-2 country code |
| `ClassificationSectionCode` | `FAT` | TRACES-NT classification section (activity type) |
| `ApprovalNumber` | `B101343` | Official establishment approval number |
| `Name` | `AIGREMONT` | Operator name |
| `Street` | `Rue des Awirs(AWR), 10` | Street address |
| `PostalCode` | `4400` | Postal code (empty when not provided) |
| `City` | `Awirs` | City / municipality |

```csv
CountryCode,ClassificationSectionCode,ApprovalNumber,Name,Street,PostalCode,City
BE,FAT,B101343,AIGREMONT,"Rue des Awirs(AWR), 10",4400,Awirs
BE,FAT,B103838,AVENO,Nieuwelandenweg  32/1,2030,Antwerpen
```

## 🔬 Observability

Logging, metrics, and traces are wired up with **OpenTelemetry**. Set the standard OTLP
endpoint environment variable to stream telemetry anywhere that speaks OTLP:

```bash
OTEL_EXPORTER_OTLP_ENDPOINT=https://your-collector:4317 ./scrape.cs
```

## 🧱 How it works

```
TRACES-NT API
      │  GET publication?countryCode=BE
      ▼
Establishment listings (per classification section)
      │  GET publication/establishments/BE/FAT?max=1000&offset=…
      │  GET publication/establishments/BE/FAT?max=1000&offset=1000 …
      ▼
Streaming rows ──► CSV file (header + one row per establishment)
```

- Countries are iterated from .NET's ISO region data, sorted alphabetically (`DE`, `FR`, …).
- Each section is paginated in **chunks of 1000** until a short page is returned.
- A **token-bucket rate limiter (1 req/s, queue of 10)** plus the .NET Standard Resilience
  handler keeps the crawl considerate of the public API.

## 🛠️ Development

The scraper is a [file-based app](https://learn.microsoft.com/dotnet/core/tools/dotnet-run)
that `#:include`s its sources from [`src/`](src/):

```
scrape.cs                 entry point, options, validation
src/client.cs             TRACES-NT HTTP client (listings + establishments)
src/worker.cs             background worker: crawl + resume/pagination + CSV writing
src/records.cs            JSON DTOs for the TRACES-NT API
src/csv.cs                CSV row record
src/servicedefaults.cs    OpenTelemetry wiring
```

NuGet packages are pinned centrally in [`Directory.Packages.props`](Directory.Packages.props).

```bash
# run from the repo root
./scrape.cs --Scraper:OutputFilePath=out.csv --Scraper:CountryCodes:0=BE
```

## 📜 License & legal

- Source code is licensed under the **GNU Affero General Public License v3** — see
  [LICENSE](LICENSE).
- The TRACES-NT data belongs to the European Commission and is published by them; check
  their terms before redistributing whatever you scrape.
- Please do not hammer the EU endpoints: keep the default rate limiting in place.

## 🤝 Contributing

Ideas, bug reports, and pull requests are very welcome — this is an Open Food Facts
project, and we love community contributions. See [SECURITY](SECURITY.md) for how to
report a vulnerability.