using Agenda.Core.Dtos.Seguimiento;
using Agenda.Infrastructure.Context.Reports.Agenda.Pdf;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Event;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.Extensions.Configuration;

namespace Agenda.Infrastructure.Context.Reports.Seguimiento.Pdf;

public class SeguimientoPdfBuilder(IConfiguration configuration)
{
    private readonly IConfiguration _configuration = configuration;

    private const float DefaultFontSize = 8f;
    private const float SmallFontSize = 7f;
    private const float SectionHeaderSize = 11f;
    private static readonly iText.Layout.Borders.Border ThinBorder = new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.5f);
    private static readonly iText.Layout.Borders.Border ThickBorder = new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.8f);
    private static readonly iText.Layout.Borders.Border NoBorder = new iText.Layout.Borders.SolidBorder(PdfDocumentConfigurator.BorderColor, 0.0f);

    public void CreateSeguimientoReport(Stream outputStream, EventoConSeguimientosDto seguimientoDto)
    {
        using var writer = new PdfWriter(outputStream);
        using var pdf = new PdfDocument(writer);
        using var document = new Document(pdf);

        PdfDocumentConfigurator.ConfigureDocument(document);
        pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new HeaderFooterEventHandler(document));

        if (seguimientoDto is null)
        {
            PdfDocumentConfigurator.AddEmptyReportMessage(document);
            return;
        }
        PdfDocumentConfigurator.AddTitle(document, _configuration.GetValue<string>("Reportes:Seguimiento:Titulo") ?? string.Empty, 12, 15);

        var regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        var boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

        var datosGenerales = new Dictionary<string, string>
        {
            ["Proyecto / Donación"] = seguimientoDto.Seguimientos?[0].Proyecto ?? "N/A",
            ["Nombre del Evento"] = seguimientoDto.NombreEvento ?? "N/A",
            ["Fecha del Evento"] = seguimientoDto.Fecha.ToString("dd/MM/yyyy"),
            ["Lugar"] = seguimientoDto.Lugar ?? "N/A",
            ["Funcionario Responsable"] = seguimientoDto.NombreFuncionarioSeguimiento,
            ["Compromisos"] = seguimientoDto.Observaciones ?? "N/A"
        };

        var mainTable = CreateMainContainerTable();

        AddSectionSubHeader(mainTable, 2, "1. Datos Generales", boldFont);
        AddKeyValueRows(mainTable, datosGenerales, boldFont, regularFont);
        AddSectionHeader(mainTable, 2, "Resultados Obtenidos", boldFont);
        AddSectionSubHeader(mainTable, 2, "2. Beneficiarios", boldFont);

        var apoyos = seguimientoDto.Seguimientos?.SelectMany(s => s.SeguimientoApoyo).ToList() ?? [];
        CreateBeneficiariosTable(mainTable, apoyos, boldFont, regularFont);

        AddSectionSubHeader(mainTable, 2, "3. Tipo de Beneficiarios", boldFont);
        var tipoBeneficiarios = seguimientoDto.Seguimientos?.SelectMany(s => s.SeguimientoPersona).ToList() ?? [];
        CreateTipoBeneficiarios(mainTable, tipoBeneficiarios, boldFont, regularFont);

        AddSectionSubHeader(mainTable, 2, "4. Acuerdo o Seguimiento (Próximo Evento o Acción)", boldFont);
        var primerSeguimiento = seguimientoDto.Seguimientos?.FirstOrDefault();
        CreateAcuerdoTable(mainTable, primerSeguimiento?.Acuerdos ?? "N/A", regularFont);

        AddSectionSubHeader(mainTable, 2, "5. Descripción de los Resultados", boldFont);
        CreateResultadosTable(mainTable, primerSeguimiento?.Resultados ?? "N/A", regularFont);

        AddSectionSubHeader(mainTable, 2, "6. Observaciones", boldFont);
        var observacionesRow = new Dictionary<string, string>
        {
            ["Cumplimiento de Objetivos (Si/No/Parcialmente)"] = primerSeguimiento?.Observaciones ?? "N/A",
            ["Aspectos a Mejorar Para Futuros Eventos"] = primerSeguimiento?.Mejoras ?? "N/A"
        };
        CreateObservacionesTable(mainTable, observacionesRow, boldFont, regularFont);

        var evidenciasTable = new Table(UnitValue.CreatePercentArray([50f, 50f]))
            .SetWidth(UnitValue.CreatePercentValue(100))
            .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
            .SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE)
            .SetKeepTogether(true);

        AddSectionSubHeader(evidenciasTable, 2, "7. Evidencias", boldFont);
        CreateGallery(evidenciasTable, primerSeguimiento?.Imagenes ?? []);

        mainTable.AddCell(new Cell(1, 2).Add(evidenciasTable).SetPadding(0).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

        document.Add(mainTable);
    }

    private static Table CreateMainContainerTable()
    {
        var widths = new float[] { 50f, 50f };
        return new Table(UnitValue.CreatePercentArray(widths))
            .SetWidth(UnitValue.CreatePercentValue(100))
            .SetMarginTop(6)
            .SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE)
            .SetMarginBottom(6);
    }

    private static void AddKeyValueRows(Table table, Dictionary<string, string> rows, PdfFont bold, PdfFont regular)
    {
        var widths = new float[] { 25f, 75f };
        var inner = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100));

        foreach (var (key, value) in rows)
        {
            inner.AddCell(CreateStyledCell(key, bold, DefaultFontSize, TextAlignment.LEFT, ThinBorder, isHeader: true));
            inner.AddCell(CreateStyledCell(value, regular, DefaultFontSize, TextAlignment.LEFT, ThinBorder, paddingLeft: 6));
        }

        table.AddCell(new Cell(1, 2).Add(inner).SetPadding(0));
    }

    private static void CreateBeneficiariosTable(Table container, List<Apoyos> apoyos, PdfFont bold, PdfFont regular)
    {
        var widths = new float[] { 30f, 13f, 13f, 13f, 13f, 18f };
        var table = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100))
                            .SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE);

        var headers = new[] { "Apoyos / Servicios", "Total Apoyos", "Hombres", "Mujeres", "NB", "Total Beneficiarios" };
        foreach (var header in headers)
        {
            table.AddHeaderCell(CreateStyledCell(header, bold, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
        }

        if (apoyos.Count == 0)
        {
            table.AddCell(new Cell(1, 6).Add(new Paragraph("Sin datos").SetFont(regular)).SetTextAlignment(TextAlignment.CENTER).SetPadding(4));
        }
        else
        {
            foreach (var apoyo in apoyos)
            {
                table.AddCell(CreateStyledCell(apoyo.Nombre ?? "N/A", regular, SmallFontSize, TextAlignment.LEFT, ThinBorder, padding: 4));
                table.AddCell(CreateStyledCell(apoyo.TotalApoyos.ToString(), regular, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
                table.AddCell(CreateStyledCell(apoyo.Hombres.ToString(), regular, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
                table.AddCell(CreateStyledCell(apoyo.Mujeres.ToString(), regular, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
                table.AddCell(CreateStyledCell(apoyo.Otros.ToString(), regular, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
                table.AddCell(CreateStyledCell(apoyo.TotalApoyos.ToString(), regular, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
            }
        }

        container.AddCell(new Cell(1, 2).Add(table).SetPadding(0));
    }

    private static void CreateTipoBeneficiarios(Table container, List<TipoPersonaDto> tipos, PdfFont bold, PdfFont regular)
    {
        var widths = new float[] { 70f, 30f };
        var table = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100)).SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE);

        if (tipos.Count == 0)
        {
            table.AddCell(new Cell(1, 2).Add(new Paragraph("Sin datos").SetFont(regular)).SetTextAlignment(TextAlignment.CENTER).SetPadding(4));
        }
        else
        {
            foreach (var tipo in tipos)
            {
                table.AddCell(CreateStyledCell(tipo.Nombre ?? "N/A", regular, SmallFontSize, TextAlignment.LEFT, ThinBorder, padding: 4));
                table.AddCell(CreateStyledCell("X", regular, SmallFontSize, TextAlignment.CENTER, ThinBorder, padding: 4));
            }
        }

        container.AddCell(new Cell(1, 2).Add(table).SetPadding(0));
    }

    private static void CreateAcuerdoTable(Table container, string acuerdos, PdfFont regular)
    {
        var widths = new float[] { 100f };
        var table = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100)).SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE);
        table.AddCell(CreateStyledCell(acuerdos, regular, SmallFontSize, TextAlignment.LEFT, ThinBorder, padding: 4).SetMinHeight(50));
        container.AddCell(new Cell(1, 2).Add(table).SetPadding(0));
    }

    private static void CreateResultadosTable(Table container, string resultados, PdfFont regular)
    {
        var widths = new float[] { 100f };
        var table = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100)).SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE);

        table.AddCell(CreateStyledCell("Impacto, Percepción, Comentarios y Logros Específicos:", regular, DefaultFontSize, TextAlignment.LEFT, ThinBorder, isHeader: true, padding: 4));
        table.AddCell(CreateStyledCell(resultados, regular, SmallFontSize, TextAlignment.LEFT, ThickBorder, padding: 4).SetMinHeight(50));

        container.AddCell(new Cell(1, 2).Add(table).SetPadding(0));
    }

    private static void CreateObservacionesTable(Table container, Dictionary<string, string> observaciones, PdfFont bold, PdfFont regular)
    {
        var widths = new float[] { 25f, 75f };
        var table = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100)).SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE);

        foreach (var (k, v) in observaciones)
        {
            table.AddCell(CreateStyledCell(k, bold, DefaultFontSize, TextAlignment.LEFT, ThinBorder, isHeader: true, padding: 4));
            table.AddCell(CreateStyledCell(v, regular, SmallFontSize, TextAlignment.LEFT, ThickBorder, padding: 4));
        }

        container.AddCell(new Cell(1, 2).Add(table).SetPadding(0));
    }

    private static void CreateGallery(Table container, List<string> imagenes)
    {
        var widths = new float[] { 50f, 50f };
        var gallery = new Table(UnitValue.CreatePercentArray(widths)).SetWidth(UnitValue.CreatePercentValue(100)).SetBorderCollapse(BorderCollapsePropertyValue.COLLAPSE);

        if (imagenes is null || imagenes.Count == 0)
        {
            gallery.AddCell(new Cell(1, 2).Add(new Paragraph("No hay evidencias disponibles").SetFontSize(SmallFontSize)).SetTextAlignment(TextAlignment.CENTER).SetPadding(8));
            container.AddCell(new Cell(1, 2).Add(gallery).SetPadding(0));
            return;
        }

        foreach (var img in imagenes)
        {
            try
            {
                var imgData = iText.IO.Image.ImageDataFactory.Create(img);
                var imgElement = new Image(imgData)
                    .ScaleToFit(220f, 180f)
                    .SetMarginBottom(8)
                    .SetMarginLeft(4)
                    .SetMarginRight(4);

                var cell = new Cell()
                    .Add(imgElement)
                    .SetPadding(6)
                    .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE);

                gallery.AddCell(cell);
            }
            catch
            {
                gallery.AddCell(new Cell().Add(new Paragraph("Imagen no disponible").SetFontSize(SmallFontSize)).SetPadding(6).SetTextAlignment(TextAlignment.CENTER));
            }
        }

        container.AddCell(new Cell(1, 2).Add(gallery).SetPadding(0));
    }

    private static Cell CreateStyledCell(string text, PdfFont font, float size, TextAlignment alignment, iText.Layout.Borders.Border border, bool isHeader = false, float padding = 2f, float paddingLeft = 0f)
    {
        var p = new Paragraph(text ?? string.Empty).SetFont(font).SetFontSize(size);
        var cell = new Cell().Add(p)
            .SetTextAlignment(alignment)
            .SetPadding(padding)
            .SetBorderBottom(border);

        if (paddingLeft > 0) cell.SetPaddingLeft(paddingLeft);
        if (isHeader) cell.SetFontSize(size);

        return cell;
    }

    private static void AddSectionHeader(Table table, int colspan, string sectionText, PdfFont bold)
    {
        var whiteSpace = new Cell(1, colspan).Add(new Paragraph(" ")).SetBorder(iText.Layout.Borders.Border.NO_BORDER).SetPaddingTop(6f).SetPaddingBottom(6f);
        var headerCell = new Cell(1, colspan)
            .Add(new Paragraph(sectionText).SetFont(bold).SetFontSize(SectionHeaderSize))
            .SetTextAlignment(TextAlignment.CENTER)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE)
            .SetPadding(3f)
            .SetBackgroundColor(PdfDocumentConfigurator.DateHeaderBackgroundColor)
            .SetBorder(iText.Layout.Borders.Border.NO_BORDER);
        table.AddCell(whiteSpace);
        table.AddCell(headerCell).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
    }

    private static void AddSectionSubHeader(Table table, int colspan, string sectionText, PdfFont bold)
    {

        var subHeaderCell = new Cell(1, colspan)
            .Add(new Paragraph(sectionText).SetFont(bold).SetFontSize(DefaultFontSize))
            .SetTextAlignment(TextAlignment.LEFT)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE)
            .SetPaddingTop(6f)
            .SetPaddingBottom(4f)
            .SetBorder(iText.Layout.Borders.Border.NO_BORDER);

        table.AddCell(subHeaderCell);
    }
}