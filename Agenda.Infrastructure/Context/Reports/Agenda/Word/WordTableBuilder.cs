using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Core.Reports.Strategies;
using Agenda.Infrastructure.Mappers;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Word;

public class WordTableBuilder
{
    public Table CreateEventsTable(IEnumerable<Evento> eventos, TipoReporte tipoReporte)
    {
        var table = new Table();
        var strategy = ReportTableStrategyFactory.GetStrategy(tipoReporte);

        ConfigureTableProperties(table);

        if (!eventos.Any())
            return table;

        CreateTableHeader(table, strategy);

        var fechaPivot = eventos.First().fecha;
        AddDateRow(fechaPivot, strategy.GetMergeColumnsCount(), table);

        foreach (var evento in eventos)
        {
            if (evento.fecha.Date != fechaPivot.Date)
            {
                fechaPivot = evento.fecha;
                AddDateRow(fechaPivot, strategy.GetMergeColumnsCount(), table);
            }
            AddEventRow(table, evento, strategy);
        }

        return table;
    }
    private static void ConfigureTableProperties(Table table)
    {
        var tableProperties = new TableProperties(
            WordStyles.CreateDefaultTableBorders(),
            new TableJustification { Val = new EnumValue<TableRowAlignmentValues>(TableRowAlignmentValues.Center) },
            new TableWidth { Type = TableWidthUnitValues.Pct, Width = WordStyles.HalfPageTableWidth }
        );
        table.AppendChild(tableProperties);
    }
    private static void CreateTableHeader(Table table, IReportTableStrategy strategy)
    {
        var headerRow = new TableRow();
        var headers = strategy.GetHeaders();
        var columnWidths = strategy.GetColumnWidths();

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = CreateHeaderCell(headers[i], columnWidths[i]);
            headerRow.Append(cell);
        }

        table.AppendChild(headerRow);
    }
    private static TableCell CreateHeaderCell(string headerText, string width)
    {
        var cell = new TableCell();
        var paragraph = new Paragraph();
        var run = new Run();

        run.Append(WordStyles.CreateHeaderRunProperties());
        run.Append(new Text(headerText));

        paragraph.Append(WordStyles.CreateParagraphProperties(JustificationValues.Center));
        paragraph.Append(run);

        var cellProperties = new TableCellProperties(
            new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = width },
            WordStyles.CreateHeaderCellBorders()
        );

        cell.Append(cellProperties);
        cell.Append(paragraph);

        return cell;
    }
    private static void AddDateRow(DateTime fecha, int mergeColumns, Table table)
    {
        var row = new TableRow();
        var cell = new TableCell();
        var paragraph = new Paragraph();
        var run = new Run();

        run.Append(WordStyles.CreateBoldRunProperties());
        run.Append(new Text(fecha.ToString("dd 'de' MMMM 'de' yyyy")));

        paragraph.Append(WordStyles.CreateParagraphProperties(JustificationValues.Center));
        paragraph.Append(run);
        cell.Append(paragraph);

        var cellProperties = new TableCellProperties(
            new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = WordStyles.HalfPageTableWidth },
            new GridSpan { Val = mergeColumns },
            new Shading { Fill = WordStyles.ShadingGrayColor }
        );

        cell.Append(cellProperties);
        row.Append(cell);
        table.AppendChild(row);
    }
    private void AddEventRow(Table table, Evento evento, IReportTableStrategy strategy)
    {
        var row = new TableRow();
        var cellData = strategy.GetCellData(evento);

        for (int i = 0; i < cellData.Length; i++)
        {
            var cell = CreateEventCell(cellData[i], i, evento, strategy);
            row.Append(cell);
        }

        table.AppendChild(row);
    }
    private static TableCell CreateEventCell(string data, int columnIndex, Evento evento, IReportTableStrategy strategy)
    {
        var cell = new TableCell();
        var paragraph = new Paragraph();

        var alignment = strategy.GetColumnHorizontalAlignment(columnIndex);        
        paragraph.Append(WordStyles.CreateParagraphProperties(alignment.ToWordJustification()));

        if (strategy.ShouldShowMunicipio(columnIndex))
        {
            AddMunicipioToParagraph(paragraph, evento.Municipio?.municipio ?? "Sin Municipio");
        }

        var run = new Run();
        run.Append(WordStyles.CreateDefaultRunProperties());
        run.Append(new Text(data));

        paragraph.Append(run);
        cell.Append(paragraph);
        cell.Append(WordStyles.CreateCenteredCellProperties());

        return cell;
    }
    private static void AddMunicipioToParagraph(Paragraph paragraph, string municipio)
    {
        var municipioRun = new Run();
        municipioRun.Append(WordStyles.CreateBoldRunProperties());
        municipioRun.Append(new Text(municipio) { Space = SpaceProcessingModeValues.Preserve });

        paragraph.Append(municipioRun);
        paragraph.Append(new Run(new Break()));
    }
}
