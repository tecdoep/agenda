using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Agenda.Infrastructure.Context.Reports.Agenda.Word;

public static class WordStyles
{
    public const string DefaultFontFamily = "Calibri Light";

    // Tamaños de fuente (en half-points: 24 = 12pt, 40 = 20pt)
    public const string DefaultFontSize = "24";      // 12 puntos
    public const string TitleFontSize = "40";        // 20 puntos

    public const string BlackColor = "000000";
    public const string GrayColor = "808080";
    public const string LightGrayColor = "D3D3D3";
    public const string ShadingGrayColor = "D9D9D9";


    public const uint ThinBorderSize = 2;
    public const uint ThickBorderSize = 16;

    // Márgenes de página (en TWIPS: 1440 = 1 pulgada ? 2.54 cm)
    public const int DefaultTopMargin = 1440;
    public const int DefaultBottomMargin = 1440;
    public const int NarrowSideMargin = 708;

    // Anchos de tabla (en porcentaje * 100)
    public const string HalfPageTableWidth = "5000";
    public static RunProperties CreateDefaultRunProperties()
    {
        var props = new RunProperties();
        props.Append(new FontSize { Val = DefaultFontSize });
        props.Append(CreateFontFamily());
        return props;
    }
    public static RunProperties CreateBoldRunProperties()
    {
        var props = CreateDefaultRunProperties();
        props.Append(new Bold());
        return props;
    }
    public static RunProperties CreateTitleRunProperties()
    {
        var props = new RunProperties();
        props.Append(new Bold());
        props.Append(new FontSize { Val = TitleFontSize });
        props.Append(CreateFontFamily());
        return props;
    }
    public static RunProperties CreateHeaderRunProperties()
    {
        var props = CreateBoldRunProperties();
        props.Append(new Color { Val = "#009884" });
        return props;
    }
    public static RunFonts CreateFontFamily()
    {
        return new RunFonts
        {
            Ascii = DefaultFontFamily,
            HighAnsi = DefaultFontFamily,
            ComplexScript = DefaultFontFamily,
            EastAsia = DefaultFontFamily
        };
    }
    public static TableBorders CreateDefaultTableBorders()
    {
        return new TableBorders(
            new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThinBorderSize, Color = LightGrayColor },
            new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThinBorderSize, Color = LightGrayColor },
            new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThinBorderSize, Color = LightGrayColor },
            new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThinBorderSize, Color = LightGrayColor },
            new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThinBorderSize, Color = LightGrayColor },
            new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThinBorderSize, Color = LightGrayColor }
        );
    }
    public static TableCellBorders CreateHeaderCellBorders()
    {
        return new TableCellBorders(
            new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = ThickBorderSize, Color = GrayColor }
        );
    }
    public static TableCellProperties CreateCenteredCellProperties()
    {
        return new TableCellProperties(
            new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
        );
    }
    public static ParagraphProperties CreateParagraphProperties(JustificationValues justification)
    {
        var props = new ParagraphProperties();
        props.Append(new Justification { Val = justification });
        return props;
    }
    public static ParagraphProperties CreateTitleParagraphProperties()
    {
        var props = new ParagraphProperties();
        props.Append(new Justification { Val = JustificationValues.Center });
        props.Append(new SpacingBetweenLines { After = "200" });
        return props;
    }
}