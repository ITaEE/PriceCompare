# PriceCompare

**VORIQEL Labs · v1.1.0 · Windows x64**

[Release notes in English and Russian](docs/releases/v1.1.0.md) · [Changelog](CHANGELOG.md)

## Overview

PriceCompare is a local Windows desktop application for comparing two supplier or internal price lists in XLSX or CSV format.

The user independently maps the required SKU and Price columns plus optional Name and Stock columns for the old and new files. PriceCompare then compares rows by normalized SKU and reports added, removed, changed, and unchanged products.

### Run the portable version

Extract **PriceCompare-v1.1.0-win-x64.zip** to a local folder and open `PriceCompare.Wpf.exe`. Keep the executable with the other extracted files. The archive includes the .NET 8 desktop runtime. You can compare files and export reports without installing .NET or Microsoft Excel.

To try the bilingual reports, select `samples/PriceList_OLD.xlsx` and `samples/PriceList_NEW.xlsx`, map SKU, Name, Price and Stock, then click **Compare**. Choose **Русский** or **English** and click **Export Report**. The language setting applies to report headings and source labels.

## Screenshots

### Comparison results

Real sample comparison using the included CSV files.

![PriceCompare comparison results](docs/screenshots/comparison-results.png)

### Column mapping

Old and new price lists with independently detected column mappings.

![PriceCompare main window](docs/screenshots/main-window.png)

### Excel report

Generated XLSX report with price and stock changes.

![PriceCompare Excel report](docs/screenshots/excel-report.png)

## Features

- XLSX / CSV import without Microsoft Excel
- independent column mapping for old and new files
- automatic suggestions for common column names
- case-insensitive, trimmed SKU comparison
- price change detection
- price difference and percentage calculation
- stock comparison
- duplicate SKU detection
- row-level validation issues
- result filtering
- search by SKU or product name
- [Excel export](#excel-export) with English or Russian headings and color-coded price changes
- fully local processing

## Demo

### Sample Excel reports

Open the same comparison with [English headings](samples/Demo-English.xlsx) or [Russian headings](samples/Demo-Russian.xlsx). Each source workbook contained 15 rows. The comparison found 3 added, 3 removed, 6 changed and 6 unchanged products, with no errors or duplicate groups.

### CSV walkthrough

Run the included sample scenario with [samples/price-old.csv](samples/price-old.csv) and [samples/price-new.csv](samples/price-new.csv).

| Metric | Result |
| --- | ---: |
| Old rows | 8 |
| New rows | 8 |
| Added | 1 |
| Removed | 1 |
| Changed | 3 |
| Unchanged | 4 |
| Errors | 0 |
| Duplicates | 0 |

## Tech Stack

- C#
- .NET 8
- WPF
- MVVM
- async/await
- dependency injection
- ClosedXML
- CsvHelper
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Logging
- xUnit
- nullable reference types

Microsoft Office Interop, COM automation, external databases, cloud services, and unsafe code are not used.

## Architecture

PriceCompare is a small layered solution with separate domain, application, infrastructure, and UI concerns.

```text
PriceCompare.sln

src/
  PriceCompare.Core
  PriceCompare.Application
  PriceCompare.Infrastructure
  PriceCompare.Wpf

tests/
  PriceCompare.Tests

samples/
  PriceList_OLD.xlsx
  PriceList_NEW.xlsx
  Demo-English.xlsx
  Demo-Russian.xlsx
  price-old.csv
  price-new.csv
```

### PriceCompare.Core

Contains domain models, validation primitives, SKU normalization, comparison statuses, and the comparison engine.

### PriceCompare.Application

Contains application interfaces, column mapping suggestions, and the comparison workflow.

### PriceCompare.Infrastructure

Contains CSV/XLSX inspection and import implementations plus XLSX report generation.

### PriceCompare.Wpf

Contains the WPF UI, view models, commands, file-dialog service, and dependency-injection composition root.

Business comparison logic is not implemented in `MainWindow.xaml.cs`.

## Building from source

Requirements:

- Windows 10/11
- .NET 8 SDK

No Microsoft Excel installation is required.

## Build

```powershell
dotnet restore
dotnet build --configuration Release
```

### Publish for Windows x64

```powershell
dotnet publish src/PriceCompare.Wpf/PriceCompare.Wpf.csproj -c Release -r win-x64 -p:PublishProfile=win-x64 -p:DebugType=none -p:DebugSymbols=false
```

The profile writes the self-contained application to `artifacts/publish/win-x64/`. The distribution ZIP also contains sample inputs, reports and release notes.

## Run

```powershell
dotnet run --project .\src\PriceCompare.Wpf\PriceCompare.Wpf.csproj
```

## Tests

```powershell
dotnet test --configuration Release
```

Automated tests cover comparison statuses, price percentages, stock comparison, SKU normalization, duplicate handling, column mapping, CSV/XLSX import, cancellation, and malformed input. Export tests reopen generated workbooks to check localized headings, numeric values, colors, filters, frozen panes, and column visibility. File-based tests create their own temporary files and do not require Microsoft Excel.

## Usage

1. Select the old price list.
2. Select the new price list.
3. Review the automatically suggested column mapping.
4. Adjust SKU, Name, Price, or Stock mappings if needed.
5. Click **Compare**.
6. Filter the results by status or search by SKU/name.
7. Select **English** or **Русский** next to **Export Report**.
8. Click **Export Report** and choose where to save the XLSX file.

Name and Stock mappings may be left empty. Stock changes are compared only when Stock is mapped for both files.

Duplicate SKU groups are reported and all rows belonging to the duplicated SKU are excluded from comparison so the result remains deterministic.

## Supported Input

Supported formats:

- `.xlsx`
- `.csv`

Required mappings:

- SKU
- Price

Optional mappings:

- Name
- Stock

SKU values are trimmed and compared case-insensitively.

## Input example

`samples/price-old.csv`:

```csv
SKU,Name,Price,Stock
A-1001,Wireless Mouse,24.90,18
A-1002,Mechanical Keyboard,79.00,12
```

`samples/price-new.csv` intentionally uses different column names:

```csv
ProductCode,ProductName,Price,Quantity
A-1001,Wireless Mouse,26.90,20
A-1002,Mechanical Keyboard,79.00,12
```

Map `SKU` / `ProductCode` as SKU and `Stock` / `Quantity` as Stock.

## Excel export

PriceCompare uses ClosedXML to create an XLSX file locally. Export includes the full comparison even when you filter or search the results on screen. You can export the same comparison in both languages by switching the language and saving under a different name.

The language selector defaults to Russian for a Russian system UI and English otherwise. It changes report headings and source labels. Product names and the five worksheet names stay the same.

| Worksheet | Contents |
| --- | --- |
| `Summary` | PriceCompare and VORIQEL Labs branding, local comparison date and time, source file names, row counts, comparison totals, errors and duplicate groups. |
| `Changes` | Products with price or stock changes. Compare old and new prices, absolute and percentage differences, and stock levels. The SKU stays visible as you scroll horizontally. |
| `Added` | Products found only in the new file, with their new price and stock. |
| `Removed` | Products found only in the old file, with their previous price and stock. |
| `Errors` | Import issues with the source, row number when available, issue code, field and message. |

On `Changes`, **red** marks a price increase and **green** marks a decrease. A stock-only change shows a neutral gray price difference of zero. If the old price was zero, the percentage cell stays blank.

Counts, prices, percentages and stock values are numeric, so you can use them in Excel formulas. All sheets have frozen headers, filters and alternating row colors. On `Added` and `Removed`, unused columns are hidden to keep the price and stock beside the product name. Unhide them to see the same eight-column layout as `Changes`.

## Privacy

PriceCompare works fully locally and does not send file data to the internet.

Application logging is limited to technical stages, row counts, issue counts, duplicate-group counts, file extension, and exception type. It does not intentionally log SKU values, product names, prices, file contents, or personal data.

## Limitations

- exactly two files are compared at a time
- comparison key is SKU only
- only XLSX and CSV are supported
- only the first XLSX worksheet is processed
- no history database is stored
- a malformed required price causes that row to be excluded
- malformed optional stock is reported and treated as missing
- when old price is zero, percentage change is left blank because a finite percentage is undefined
- duplicate SKU rows are reported and excluded from comparison

## Roadmap

Not implemented in the current version:

- comparison of more than two files
- configurable extra columns
- fuzzy product matching
- folder monitoring
- automatic processing
- PDF reports
- database history
- CLI mode
- ERP/API integrations

## Project Purpose

This project was built as a portfolio example of a production-style Windows automation tool using C#, WPF, Excel/CSV processing, validation, testing, and layered architecture.
