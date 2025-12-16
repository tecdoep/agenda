using Agenda.Interfaces.Reports;
using Agenda.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using TextAlignment = iText.Layout.Properties.TextAlignment;

namespace Agenda.Context.Reports.Strategies;

public class GeneralTableStrategy : IReportTableStrategy
{
    public string[] GetHeaders() => ["Hora", "Evento", "Lugar"];

    public string[] GetColumnWidths() => ["500", "2500", "2000"];

    public int GetMergeColumnsCount() => 3;

    public string[] GetCellData(Evento evento)
    {
        return
        [
            evento.fecha.ToString("HH:mm"),
            evento.nombre_evento ?? "",
            evento.lugar ?? ""
        ];
    }

    public JustificationValues GetColumnJustification(int columnIndex)
    {
        return columnIndex == 1 ? JustificationValues.Left : JustificationValues.Center;
    }
    public TextAlignment GetColumnTextJustification(int columnIndex)
    {
        return (columnIndex == 0 || columnIndex == 2) ? TextAlignment.CENTER : TextAlignment.LEFT;
    }
    public bool ShouldShowMunicipio(int columnIndex)
    {
        return columnIndex == 2;
    }

    public string CellNameMerge() => "C2";

    public string ColumsToCenter() => "A";

}
