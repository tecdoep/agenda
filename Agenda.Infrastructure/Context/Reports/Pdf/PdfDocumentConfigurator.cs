using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Path = System.IO.Path;


namespace Agenda.Infrastructure.Context.Reports.Pdf;

public static class PdfDocumentConfigurator
{
    public static readonly Color HeaderBackgroundColor = new DeviceRgb(0, 152, 132);
    public static readonly Color HeaderTextColor = ColorConstants.WHITE;
    public static readonly Color DateHeaderBackgroundColor = new DeviceRgb(217, 217, 217);
    public static readonly Color BorderColor = ColorConstants.LIGHT_GRAY;

    public static void ConfigureDocument(Document document)
    {
        string fontPath = Path.Combine(Environment.CurrentDirectory, "Files", "Fonts", "Calibri-Light.ttf");
        PdfFont font = PdfFontFactory.CreateFont(fontPath);
        document.GetPdfDocument().SetDefaultPageSize(PageSize.LETTER);
        document.SetMargins(80, 28, 80, 28);
        document.SetFont(font);
        document.SetFontSize(12);
    }
    public static void AddTitle(Document document, string title)
    {
        var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var titleParagraph = new Paragraph(title)
            .SetTextAlignment(TextAlignment.CENTER)
            .SetFontSize(20)
            .SetFont(boldFont)
            .SetMarginBottom(8);

        document.Add(titleParagraph);
    }

    public static void AddEmptyReportMessage(Document document)
    {
        var message = new Paragraph("No hay eventos para mostrar en este reporte.")
            .SetTextAlignment(TextAlignment.CENTER)
            .SetFontSize(14)
            .SetMarginTop(50);

        document.Add(message);
    }
}