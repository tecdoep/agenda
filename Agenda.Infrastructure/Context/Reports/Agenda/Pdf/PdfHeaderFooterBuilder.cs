using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Path = System.IO.Path;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Pdf;

public static class PdfHeaderFooterBuilder
{
    public static void AddLeyenda(PdfDocument pdf, PdfPage page)
    {
        string fontPath = Path.Combine(Environment.CurrentDirectory, "Files", "Fonts", "GandhiSerif-Italic.otf");
        PdfFont gandhiSerifFont = PdfFontFactory.CreateFont(fontPath);
        string leyendaText = "2026, \"Año de Jaime Sabines Gutiérrez\"";

        float[] widths = { 100f };
        Table leyendaTable = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

        Cell leyendaCell = new Cell()
             .Add(new Paragraph(leyendaText)
                 .SetFont(gandhiSerifFont)
                 .SetFontSize(8)
                 .SetMultipliedLeading(1.0f)
                 .SetMargin(0))
             .SetBorder(Border.NO_BORDER)
             .SetPadding(1)
             .SetTextAlignment(TextAlignment.CENTER)
             .SetVerticalAlignment(VerticalAlignment.MIDDLE);

        leyendaTable.AddCell(leyendaCell);

        Rectangle pageSize = page.GetPageSize();
        float marginTop = 60f;
        float headerHeight = 25f;
        float headerY = pageSize.GetHeight() - marginTop - headerHeight;

        PdfCanvas canvas = new(
            page.NewContentStreamBefore(),
            page.GetResources(),
            pdf
        );

        Rectangle headerArea = new(
            pageSize.GetLeft() + 10,
            headerY,
            pageSize.GetWidth() - 20,
            headerHeight
        );

        Canvas layoutCanvas = new(canvas, headerArea);
        layoutCanvas.Add(leyendaTable);
        layoutCanvas.Close();
    }
    public static void AddImages(PdfDocument pdf, PdfPage page)
    {
        float[] widths = { 30f, 40f, 30f };
        var imagesTable = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

        string logo1Path = Path.Combine(Environment.CurrentDirectory, "Files", "Images", "chiapas.png");
        string logo2Path = Path.Combine(Environment.CurrentDirectory, "Files", "Images", "dif.png");

        var logo1 = new Image(iText.IO.Image.ImageDataFactory.Create(logo1Path)).ScaleToFit(90f,90f);
        var logo2 = new Image(iText.IO.Image.ImageDataFactory.Create(logo2Path)).SetAutoScale(true);

        Cell cellLogoDif = new Cell()
            .Add(logo1)
            .SetBorder(Border.NO_BORDER)
            .SetTextAlignment(TextAlignment.LEFT)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE)
            .SetPadding(5);

        Cell spacerCell = new Cell()
            .SetBorder(Border.NO_BORDER);

        Cell cellLogoChiapas = new Cell()
            .Add(logo2)
            .SetBorder(Border.NO_BORDER)
            .SetTextAlignment(TextAlignment.RIGHT)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE)
            .SetPadding(5);

        imagesTable.AddCell(cellLogoDif);
        imagesTable.AddCell(spacerCell);
        imagesTable.AddCell(cellLogoChiapas);

        var pageSize = page.GetPageSize();
        float marginTop = 10f;
        float headerHeight = 70f;
        float headerY = pageSize.GetHeight() - marginTop - headerHeight;

        var canvas = new PdfCanvas(
            page.NewContentStreamBefore(),
            page.GetResources(),
            pdf
        );

        var headerArea = new Rectangle(
            pageSize.GetLeft() + 20,
            headerY,
            pageSize.GetWidth() - 20,
            headerHeight
        );

        Canvas layoutCanvas = new(canvas, headerArea);
        layoutCanvas.Add(imagesTable);
        layoutCanvas.Close();
    }
    public static void AddFooter(PdfDocument pdf, PdfPage page, int currentPage, int totalPages)
    {
        float[] widths = { 48f, 52f };
        Table footerTable = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

        Color backgroundColor = WebColors.GetRGBColor("#009884");
        PdfFont arialFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

        string footerText = "Libramiento Norte Oriente S/N Esq. Paso Limón, Planta Baja\n" +
                           "Tuxtla Gutiérrez, Chiapas,(961) 61 7 00 20, Ext. 55000\n" +
                           "www.difchiapas.gob.mx";

        Cell contactCell = new Cell()
            .Add(new Paragraph(footerText)
                .SetFont(arialFont)
                .SetFontSize(8)
                .SetFontColor(ColorConstants.WHITE)
                .SetMultipliedLeading(1.0f)
                .SetMargin(0))
            .SetBorder(Border.NO_BORDER)
            .SetPadding(8)
            .SetBackgroundColor(backgroundColor)
            .SetTextAlignment(TextAlignment.LEFT)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE);

        string pageText = $"Página {currentPage}";

        Cell pageCell = new Cell()
            .Add(new Paragraph(pageText)
                .SetFont(arialFont)
                .SetFontSize(8)
                .SetFontColor(ColorConstants.BLACK)
                .SetMultipliedLeading(1.0f)
                .SetMargin(0))
            .SetBorder(Border.NO_BORDER)
            .SetPadding(8)
            .SetTextAlignment(TextAlignment.RIGHT)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE);

        footerTable.AddCell(contactCell);
        footerTable.AddCell(pageCell);

        Rectangle pageSize = page.GetPageSize();
        float footerHeight = 40;
        float footerY = 30;

        PdfCanvas canvas = new(
            page.NewContentStreamBefore(),
            page.GetResources(),
            pdf
        );

        Rectangle footerArea = new(
            pageSize.GetLeft(),
            footerY,
            pageSize.GetWidth() - 20,
            footerHeight
        );

        Canvas layoutCanvas = new(canvas, footerArea);
        layoutCanvas.Add(footerTable);
        layoutCanvas.Close();
    }
}