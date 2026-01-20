using HorizontalAlignmentCore = Agenda.Core.Enums.HorizontalAlignment;
using JustificationWord = DocumentFormat.OpenXml.Wordprocessing.JustificationValues;
using TextAlignmentPdf = iText.Layout.Properties.TextAlignment;

namespace Agenda.Infrastructure.Mappers;

/// <summary>
/// Convierte los enums agnósticos de Core a tipos específicos de las bibliotecas
/// </summary>
public static class AlignmentMapper
{
    /// <summary>
    /// Convierte HorizontalAlignment (Core) a JustificationValues (OpenXML/Word)
    /// </summary>
    public static JustificationWord ToWordJustification(this HorizontalAlignmentCore alignment)
    {
        return alignment switch
        {
            HorizontalAlignmentCore.Left => JustificationWord.Left,
            HorizontalAlignmentCore.Center => JustificationWord.Center,
            HorizontalAlignmentCore.Right => JustificationWord.Right,
            HorizontalAlignmentCore.Justify => JustificationWord.Both,
            _ => JustificationWord.Left
        };
    }

    /// <summary>
    /// Convierte HorizontalAlignment (Core) a TextAlignment (iText7/PDF)
    /// </summary>
    public static TextAlignmentPdf ToPdfTextAlignment(this HorizontalAlignmentCore alignment)
    {
        return alignment switch
        {
            HorizontalAlignmentCore.Left => TextAlignmentPdf.LEFT,
            HorizontalAlignmentCore.Center => TextAlignmentPdf.CENTER,
            HorizontalAlignmentCore.Right => TextAlignmentPdf.RIGHT,
            HorizontalAlignmentCore.Justify => TextAlignmentPdf.JUSTIFIED,
            _ => TextAlignmentPdf.LEFT
        };
    }
}