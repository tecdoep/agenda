using Agenda.Interfaces.Reports;
using Agenda.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using TextAlignment = iText.Layout.Properties.TextAlignment;

namespace Agenda.Context.Reports.Strategies;

public class AgendaTableStrategy : IReportTableStrategy
{
    public string[] GetHeaders() => ["ACTIVIDADES", "ACUERDOS"];

    public string[] GetColumnWidths() => ["2700", "2300"];

    public int GetMergeColumnsCount() => 2;

    public string[] GetCellData(Evento evento)
    {
        return
        [
            evento.nombre_evento ?? "",
            evento.acuerdos ?? ""
        ];
    }

    public JustificationValues GetColumnJustification(int columnIndex)
    {
        return columnIndex == 0 ? JustificationValues.Both : JustificationValues.Center;
    }
    public TextAlignment GetColumnTextJustification(int columnIndex)
    {
        return TextAlignment.LEFT;
    }
    public bool ShouldShowMunicipio(int columnIndex)
    {
        return false;
    }

    public string CellNameMerge() => "C2";

    public string ColumsToCenter() => "";
}
