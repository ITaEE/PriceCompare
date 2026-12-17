using ClosedXML.Excel;

namespace PriceCompare.Infrastructure;

internal static class ExcelReportStyle
{
    private static readonly XLColor Navy = XLColor.FromHtml("#0F172A");
    private static readonly XLColor Blue = XLColor.FromHtml("#2563EB");
    private static readonly XLColor Stripe = XLColor.FromHtml("#EFF6FF");
    private static readonly XLColor Increase = XLColor.FromHtml("#B91C1C");
    private static readonly XLColor Decrease = XLColor.FromHtml("#047857");
    private static readonly XLColor Neutral = XLColor.FromHtml("#475569");

    public static void SetBrand(IXLWorksheet sheet)
    {
        var banner = sheet.Range("A1:B1");
        banner.Style.Fill.BackgroundColor = Navy;
        banner.Style.Font.FontColor = XLColor.White;
        banner.Style.Font.Bold = true;
        sheet.Row(1).Height = 38;
        sheet.Cell("A1").Value = "PriceCompare";
        sheet.Cell("A1").Style.Font.FontSize = 19;
        sheet.Cell("B1").Value = "VORIQEL Labs";
        sheet.Cell("B1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
    }

    public static void SetPriceDirection(IXLRange cells, decimal difference)
    {
        cells.Style.Font.FontColor = difference switch
        {
            > 0 => Increase,
            < 0 => Decrease,
            _ => Neutral
        };
        cells.Style.Font.Bold = difference != 0;
    }

    public static IXLWorksheet CreateSheet(XLWorkbook workbook, string name)
    {
        var sheet = workbook.Worksheets.Add(name);
        sheet.ShowGridLines = false;
        sheet.TabColor = name == "Summary" ? Navy : Blue;
        sheet.Style.Font.FontName = "Calibri";
        sheet.Style.Font.FontSize = 11;
        sheet.Style.Font.FontColor = Navy;
        sheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        sheet.RowHeight = 21;
        return sheet;
    }

    public static void FormatTable(IXLWorksheet sheet, int headerRow, int lastRow, params double[] widths)
    {
        for (var i = 0; i < widths.Length; i++)
            sheet.Column(i + 1).Width = widths[i];

        var header = sheet.Range(headerRow, 1, headerRow, widths.Length);
        header.Style.Fill.BackgroundColor = Blue;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Font.Bold = true;
        sheet.Row(headerRow).Height = 28;
        sheet.SheetView.FreezeRows(headerRow);
        sheet.Range(headerRow, 1, lastRow, widths.Length).SetAutoFilter();

        for (var row = headerRow + 2; row <= lastRow; row += 2)
            sheet.Range(row, 1, row, widths.Length).Style.Fill.BackgroundColor = Stripe;
    }
}
