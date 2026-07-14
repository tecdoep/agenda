using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Core.Reports.Strategies;
using ClosedXML.Excel;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Excel;

public class ExcelTableBuilder
{
    readonly int headerRow = 4;
    public void CreateEventsTable(IXLWorksheet worksheet, IEnumerable<Evento> eventos, TipoReporte tipoReporte)
    {
        int counter = 5;
        var strategy = ReportTableStrategyFactory.GetStrategy(tipoReporte);

        if (!eventos.Any())
            return;

        SetTitle(worksheet, tipoReporte.GetDescription(), strategy.CellNameMerge());

        CreateTableHeader(worksheet, strategy);

        var fechaPivot = eventos.First().fecha;

        AddDateRow(fechaPivot, strategy.GetMergeColumnsCount(), worksheet, counter);

        foreach (var evento in eventos)
        {
            if (evento.fecha.Date != fechaPivot.Date)
            {
                fechaPivot = evento.fecha;
                counter++;
                AddDateRow(fechaPivot, strategy.GetMergeColumnsCount(), worksheet, counter);
            }
            counter++;
            AddEventRow(worksheet, evento, strategy, counter);
        }

        ExcelStyles.ApplyTableBorders(worksheet);
        ExcelStyles.ConfigurePrintArea(worksheet);
        ExcelStyles.CenterColumns(worksheet, strategy.ColumsToCenter());
    }
    private static void SetTitle(IXLWorksheet worksheet, string title, string cellMerge)
    {
        worksheet.Range("A2:" + cellMerge)
            .Merge().SetValue(title)
            .Style.Font.SetFontSize(20)
            .Font.SetBold(true)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        worksheet.Row(2).Height = 25;
    }
    private void CreateTableHeader(IXLWorksheet worksheet, IReportTableStrategy strategy)
    {
        var headers = strategy.GetHeaders();

        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(headerRow, i + 1).Value = headers[i];
        }

        /* var range = $"A1:D{headers.Length}";

         worksheet.Range(range).Style.Alignment.SetWrapText(true);*/

        int lastColumn = headers.Length;
        var headerRange = worksheet.Range(headerRow, 1, headerRow, lastColumn);

        headerRange.Style
            .Alignment.SetWrapText(true)
            .Font.SetBold(true)
            .Fill.SetBackgroundColor(XLColor.Black)
            .Font.SetFontColor(XLColor.White)
            .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center);

        worksheet.Row(4).Height = 18;
    }
    private static void AddDateRow(DateTime fecha, int mergeColumns, IXLWorksheet worksheet, int counter)
    {
        worksheet.Range(worksheet.Cell(counter, 1), worksheet.Cell(counter, mergeColumns))
            .Merge()
            .SetValue(fecha.ToString("dd 'de' MMMM 'de' yyyy"))
            .Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Fill.SetBackgroundColor(XLColor.LightGray);
    }
    private static void AddEventRow(IXLWorksheet worksheet, Evento evento, IReportTableStrategy strategy, int counter)
    {
        var cellData = strategy.GetCellData(evento);

        for (int i = 0; i < cellData.Length; i++)
        {
            worksheet.Cell(counter, i + 1).Value = cellData[i];
        }

    }
}