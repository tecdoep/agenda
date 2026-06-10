using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Path = System.IO.Path;


namespace Agenda.Infrastructure.Context.Reports.Agenda.Pdf;

public static class PdfDocumentConfigurator
{
    public static readonly Color HeaderBackgroundColor = new DeviceRgb(0, 152, 132);
    public static readonly Color HeaderTextColor = ColorConstants.WHITE;
    public static readonly Color DateHeaderBackgroundColor = new DeviceRgb(217, 217, 217);
    public static readonly Color BorderColor = ColorConstants.LIGHT_GRAY;
    public const float HeaderHeight = 60f;         
    public const float HeaderTopOffset = 10f;      
    public const float HeaderReservedPadding = 6f; 

    public static void ConfigureDocument(Document document)
    {
        string fontPath = Path.Combine(Environment.CurrentDirectory, "Files", "Fonts", "Calibri-Light.ttf");
        PdfFont font = PdfFontFactory.CreateFont(fontPath);
        document.GetPdfDocument().SetDefaultPageSize(PageSize.LETTER);

        // Reservar en el top margin el espacio necesario para el header
        var topMargin = HeaderHeight + HeaderTopOffset + HeaderReservedPadding;
        // bottom margin puede quedar como antes (80)
        document.SetMargins(topMargin, 28, 80, 28);

        document.SetFont(font);
        document.SetFontSize(12);
    }
    public static void AddTitle(Document document, string title,int fontSize=20,int marginTop=5)
    {
        var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var titleParagraph = new Paragraph(title)
            .SetTextAlignment(TextAlignment.CENTER)
            .SetFontSize(fontSize)
            .SetFont(boldFont)
            .SetMarginTop(marginTop)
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