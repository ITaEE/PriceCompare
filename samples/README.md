# Sample comparisons

## Excel reports

[English](Demo-English.xlsx) and [Russian](Demo-Russian.xlsx) versions of the same [Excel report](../README.md#excel-export) show 3 added, 3 removed, 6 changed and 6 unchanged products. These reports use a separate pair of XLSX price lists.

## CSV comparison

Use `price-old.csv` as the old file and `price-new.csv` as the new file.

Suggested mappings:

| Logical field | Old file | New file |
|---|---|---|
| SKU | SKU | ProductCode |
| Name | Name | ProductName |
| Price | Price | Price |
| Stock | Stock | Quantity |

Expected summary:

- Old rows: 8
- New rows: 8
- Added: 1 (`A-1009`)
- Removed: 1 (`A-1006`)
- Changed: 3 (`A-1001`, `A-1003`, `A-1005`)
- Unchanged: 4
- Errors: 0
- Duplicates: 0
