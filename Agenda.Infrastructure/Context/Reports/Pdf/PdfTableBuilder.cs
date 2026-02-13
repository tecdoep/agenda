using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Core.Reports.Strategies;
using Agenda.Infrastructure.Mappers;
using DocumentFormat.OpenXml.Presentation;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Event;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Text = iText.Layout.Element.Text;

namespace Agenda.Infrastructure.Context.Reports.Pdf;

public class PdfTableBuilder
{
    public static void CreateEventsTable(Stream outputStream, IEnumerable<Evento> eventos, TipoReporte tipoReporte)
    {
        var strategy = ReportTableStrategyFactory.GetStrategy(tipoReporte);

        using var writer = new PdfWriter(outputStream);
        using var pdf = new PdfDocument(writer);
        using var document = new Document(pdf);

        pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new HeaderFooterEventHandler());

        PdfDocumentConfigurator.ConfigureDocument(document);

        if (!eventos.Any())
        {
            PdfDocumentConfigurator.AddEmptyReportMessage(document);
        }
        else
        {
            PdfDocumentConfigurator.AddTitle(document, tipoReporte.GetDescription());

            var table = CreateTableWithHeaders(strategy);
            var colspan = strategy.GetMergeColumnsCount();

            var fechaPivot = eventos.First().fecha;

            AddDateHeader(table, colspan, fechaPivot);

            foreach (var evento in eventos)
            {
                if (evento.fecha.Date != fechaPivot.Date)
                {
                    fechaPivot = evento.fecha;
                    AddDateHeader(table, colspan, fechaPivot);
                }

                AddEventRow(table, evento, strategy);
            }

            document.Add(table);
        }
    }

    private static Table CreateTableWithHeaders(IReportTableStrategy strategy)
    {
        var headers = strategy.GetHeaders();
        var columnWidths = strategy.GetColumnWidths();
        var widths = columnWidths.Select(w => float.Parse(w)).ToArray();

        var table = new Table(UnitValue.CreatePercentArray(widths))
            .SetWidth(UnitValue.CreatePercentValue(100))
            .SetMarginBottom(0)
            .SetMarginTop(0);

        var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

        foreach (var header in headers)
        {
            var headerCell = new Cell()
                .Add(new Paragraph(header).SetFont(boldFont))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBackgroundColor(PdfDocumentConfigurator.HeaderBackgroundColor)
                .SetFontColor(PdfDocumentConfigurator.HeaderTextColor)
                .SetPadding(4)
                .SetBorderBottom(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.HeaderBackgroundColor, 0.5f));

            table.AddHeaderCell(headerCell);
        }

        return table;
    }

    private static void AddDateHeader(Table table, int colspan, DateTime fecha)
    {
        var dateText = fecha.ToString("dd 'de' MMMM 'de' yyyy");

        var cell = new Cell(1, colspan)
            .Add(new Paragraph(dateText)
            .SetFontSize(12))
            .SetTextAlignment(TextAlignment.CENTER)
            .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE)
            .SetPadding(2f)
            .SetBackgroundColor(PdfDocumentConfigurator.DateHeaderBackgroundColor)
            .SetBorderBottom(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
            .SetBorderLeft(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
            .SetBorderRight(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
            .SetBorderTop(iText.Layout.Borders.Border.NO_BORDER);

        table.AddCell(cell);
    }

    private static void AddEventRow(Table table, Evento evento, IReportTableStrategy strategy)
    {
        var cellData = strategy.GetCellData(evento);

        for (int i = 0; i < cellData.Length; i++)
        {
            var alignment = strategy.GetColumnHorizontalAlignment(i);

            if (strategy.ShouldShowMunicipio(i))
            {
                var municipio = evento.Municipio?.municipio ?? "";
                if (!string.IsNullOrEmpty(municipio))
                {                    
                    var paragraph = new Paragraph()
                        .SetTextAlignment(alignment.ToPdfTextAlignment())
                        .SetMultipliedLeading(1.0f);
                    
                    if (!string.IsNullOrEmpty(cellData[i]))
                    {
                        paragraph.Add(new Text(cellData[i]));
                        paragraph.Add(new Text("\n"));
                    }
                    var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                    paragraph.Add(new Text(municipio).SetFont(boldFont).SetFontSize(9));

                    var cellConcat = new Cell()
                        .Add(paragraph)
                        .SetTextAlignment(TextAlignment.LEFT)
                        .SetPadding(4)
                        .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE)
                        .SetBorderBottom(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
                        .SetBorderLeft(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
                        .SetBorderRight(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f));

                    table.AddCell(cellConcat);
                    continue;
                }
            }

            var cell = new Cell()
            .Add(new Paragraph(cellData[i] ?? "")
                .SetTextAlignment(alignment.ToPdfTextAlignment())
                .SetMultipliedLeading(1.0f)
                )
            .SetTextAlignment(TextAlignment.LEFT)
            .SetPadding(4)
            .SetVerticalAlignment(iText.Layout.Properties.VerticalAlignment.MIDDLE)
            .SetBorderBottom(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
            .SetBorderLeft(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f))
            .SetBorderRight(new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f));

            table.AddCell(cell);
        }
    }
}