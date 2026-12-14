using ClosedXML.Excel;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Excel;

public static class ExcelStyles
{

    public static void ApplyTableBorders(IXLWorksheet worksheet)
    {
        var docRange = worksheet.Range(worksheet.FirstCellUsed().Address, worksheet.LastCellUsed().Address);
        if (docRange == null) return;
        docRange.Style
            .Alignment.SetWrapText(true)
            .Border.SetInsideBorder(XLBorderStyleValues.Thin)
            .Border.SetInsideBorderColor(XLColor.LightGray)
            .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
            .Border.SetOutsideBorderColor(XLColor.LightGray)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
    }
    public static void ConfigurePrintArea(IXLWorksheet worksheet)
    {
        var docRange = worksheet.Range(worksheet.FirstCellUsed().Address, worksheet.LastCellUsed().Address);
        worksheet.PageSetup.PrintAreas.Clear();
        if (docRange == null) return;

        worksheet.PageSetup.PrintAreas.Add(docRange.RangeAddress.ToString());
        worksheet.PageSetup.FitToPages(1, 0);
    }
    public static void CenterColumns(IXLWorksheet worksheet, string columns)
    {
        if (string.IsNullOrEmpty(columns))
            return;

        worksheet.Columns(columns).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
    }

    public static void DefaultWith(IXLWorksheet worksheet, string columns)
    {
        if (string.IsNullOrEmpty(columns))
            return;

        worksheet.Columns(columns).Width = 40;
    }
}
