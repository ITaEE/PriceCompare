using ClosedXML.Excel;
using Microsoft.Extensions.Logging;
using PriceCompare.Application;
using PriceCompare.Core;

namespace PriceCompare.Infrastructure;

public sealed class ExcelReportExporter(ILogger<ExcelReportExporter> logger) : IReportExporter
{
    public Task ExportAsync(
        string destinationPath,
        ComparisonResult result,
        CancellationToken cancellationToken = default,
        ReportLanguage language = ReportLanguage.English) =>
        Task.Run(() => Export(destinationPath, result, cancellationToken, language), cancellationToken);

    private void Export(string destinationPath, ComparisonResult result, CancellationToken cancellationToken, ReportLanguage language)
    {
        if (string.IsNullOrWhiteSpace(destinationPath))
            throw new ArgumentException("Destination path is required.", nameof(destinationPath));

        ArgumentNullException.ThrowIfNull(result);

        logger.LogInformation("Report export started. Stage: Export.");

        using var workbook = new XLWorkbook();

        var russian = language == ReportLanguage.Russian;
        AddSummary(workbook, result, russian);
        AddItemsSheet(workbook, "Changes", result.Items.Where(x => x.Status == ComparisonStatus.Changed), russian, cancellationToken);
        AddItemsSheet(workbook, "Added", result.Items.Where(x => x.Status == ComparisonStatus.Added), russian, cancellationToken);
        AddItemsSheet(workbook, "Removed", result.Items.Where(x => x.Status == ComparisonStatus.Removed), russian, cancellationToken);
        AddErrors(workbook, result, russian, cancellationToken);

        workbook.SaveAs(destinationPath);

        logger.LogInformation("Report export completed. Stage: Export.");
    }

    private static void AddSummary(XLWorkbook workbook, ComparisonResult result, bool russian)
    {
        var ws = ExcelReportStyle.CreateSheet(workbook, "Summary");
        var metrics = new (string Label, int Value)[]
        {
            (russian ? "Строк в старом файле" : "Old rows", result.OldRows),
            (russian ? "Строк в новом файле" : "New rows", result.NewRows),
            (russian ? "Добавлено" : "Added", result.Added),
            (russian ? "Удалено" : "Removed", result.Removed),
            (russian ? "Изменено" : "Changed", result.Changed),
            (russian ? "Без изменений" : "Unchanged", result.Unchanged),
            (russian ? "Ошибки" : "Errors", result.Errors),
            (russian ? "Группы дубликатов" : "Duplicate groups", result.Duplicates)
        };

        const int header = 6;
        ExcelReportStyle.FormatTable(ws, header, header + metrics.Length, 32, 54);
        ExcelReportStyle.SetBrand(ws);
        ws.Cell("A2").Value = russian ? "Дата и время сравнения" : "Comparison completed";
        ws.Cell("B2").Value = result.ComparedAt;
        ws.Cell("B2").Style.DateFormat.Format = russian ? "dd.mm.yyyy hh:mm:ss" : "yyyy-mm-dd hh:mm:ss";
        ws.Cell("A3").Value = russian ? "Старый файл" : "Old file";
        ws.Cell("B3").Value = Path.GetFileName(result.OldImport.FilePath);
        ws.Cell("A4").Value = russian ? "Новый файл" : "New file";
        ws.Cell("B4").Value = Path.GetFileName(result.NewImport.FilePath);
        ws.Range("B2:B4").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        ws.Range("B3:B4").Style.Alignment.WrapText = true;
        ws.Row(5).Height = 8;
        ws.Cell(header, 1).Value = russian ? "Показатель" : "Metric";
        ws.Cell(header, 2).Value = russian ? "Значение" : "Value";
        for (var i = 0; i < metrics.Length; i++)
        {
            var row = header + i + 1;
            ws.Cell(row, 1).Value = metrics[i].Label;
            ws.Cell(row, 2).Value = metrics[i].Value;
        }

        var values = ws.Range(header + 1, 2, header + metrics.Length, 2);
        values.Style.NumberFormat.Format = "#,##0";
        values.Style.Font.Bold = true;
        values.Style.Font.FontSize = 13;
    }

    private static void AddItemsSheet(
        XLWorkbook workbook,
        string name,
        IEnumerable<ComparisonItem> items,
        bool russian,
        CancellationToken cancellationToken)
    {
        var ws = ExcelReportStyle.CreateSheet(workbook, name);
        string[] headers = russian
            ? ["Артикул", "Наименование", "Старая цена", "Новая цена", "Разница в цене", "Изменение, %", "Старый остаток", "Новый остаток"]
            : ["SKU", "Name", "Old price", "New price", "Price difference", "Change, %", "Old stock", "New stock"];

        for (var i = 0; i < headers.Length; i++)
            ws.Cell(1, i + 1).Value = headers[i];

        var row = 2;
        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ws.Cell(row, 1).Value = item.Sku;
            ws.Cell(row, 2).Value = item.Name ?? string.Empty;
            SetNullableNumber(ws.Cell(row, 3), item.OldPrice);
            SetNullableNumber(ws.Cell(row, 4), item.NewPrice);
            SetNullableNumber(ws.Cell(row, 5), item.PriceDifference);
            SetNullableNumber(ws.Cell(row, 6), item.PriceDifferencePercent);
            SetNullableNumber(ws.Cell(row, 7), item.OldStock);
            SetNullableNumber(ws.Cell(row, 8), item.NewStock);
            if (item.PriceDifference is decimal difference)
                ExcelReportStyle.SetPriceDirection(ws.Range(row, 5, row, 6), difference);
            row++;
        }

        ExcelReportStyle.FormatTable(ws, 1, row - 1, 18, 38, 17, 17, 20, 18, 21, 21);
        // Keep the eight-column schema, but show only the applicable side for one-sided items.
        switch (name)
        {
            case "Added":
                ws.Column(3).Hide();
                ws.Columns(5, 7).Hide();
                break;
            case "Removed":
                ws.Columns(4, 6).Hide();
                ws.Column(8).Hide();
                break;
            case "Changes":
                ws.SheetView.Freeze(1, 1);
                break;
        }

        ws.Columns(1, 2).Style.Alignment.WrapText = true;
        ws.Column(3).Style.NumberFormat.Format = "#,##0.00";
        ws.Column(4).Style.NumberFormat.Format = "#,##0.00";
        ws.Column(5).Style.NumberFormat.Format = "+#,##0.00;-#,##0.00;0.00";
        ws.Column(6).Style.NumberFormat.Format = "+0.00%;-0.00%;0.00%";
        ws.Column(7).Style.NumberFormat.Format = "#,##0.##";
        ws.Column(8).Style.NumberFormat.Format = "#,##0.##";
    }

    private static void AddErrors(
        XLWorkbook workbook,
        ComparisonResult result,
        bool russian,
        CancellationToken cancellationToken)
    {
        var ws = ExcelReportStyle.CreateSheet(workbook, "Errors");
        string[] headers = russian
            ? ["Источник", "Строка", "Код", "Поле", "Сообщение"]
            : ["Source", "Row", "Code", "Field", "Message"];

        for (var i = 0; i < headers.Length; i++)
            ws.Cell(1, i + 1).Value = headers[i];

        var row = 2;
        foreach (var entry in EnumerateIssues(result, russian))
        {
            cancellationToken.ThrowIfCancellationRequested();
            ws.Cell(row, 1).Value = entry.Source;
            if (entry.Issue.RowNumber.HasValue)
                ws.Cell(row, 2).Value = entry.Issue.RowNumber.Value;
            ws.Cell(row, 3).Value = entry.Issue.Code;
            ws.Cell(row, 4).Value = entry.Issue.Field ?? string.Empty;
            ws.Cell(row, 5).Value = entry.Issue.Message;
            row++;
        }

        ExcelReportStyle.FormatTable(ws, 1, row - 1, 20, 13, 30, 22, 64);
        ws.Columns(3, 5).Style.Alignment.WrapText = true;
    }

    private static IEnumerable<(string Source, ImportIssue Issue)> EnumerateIssues(ComparisonResult result, bool russian)
    {
        foreach (var issue in result.OldImport.Issues)
            yield return (russian ? "Старый файл" : "Old", issue);

        foreach (var issue in result.NewImport.Issues)
            yield return (russian ? "Новый файл" : "New", issue);
    }

    private static void SetNullableNumber(IXLCell cell, decimal? value)
    {
        if (value.HasValue)
            cell.Value = (double)value.Value;
    }
}
