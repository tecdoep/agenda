using Agenda.Interfaces.Reports;
using Agenda.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using TextAlignment = iText.Layout.Properties.TextAlignment;

namespace Agenda.Context.Reports.Strategies;

public class ActividadesTableStrategy : IReportTableStrategy
{
    public string[] GetHeaders() => ["Hora", "Evento", "Lugar", "Acuerdos"];

    public string[] GetColumnWidths() => ["400", "1600", "900", "2100"];

    public int GetMergeColumnsCount() => 4;

    public string[] GetCellData(Evento evento)
    {
        return
        [
            evento.fecha.ToString("HH:mm"),
            evento.nombre_evento ?? "",
            evento.lugar ?? "",
            evento.acuerdos ?? ""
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
    public string CellNameMerge() => "D2";

    public string ColumsToCenter() => "A,C";
}
