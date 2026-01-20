using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;

namespace Agenda.Core.Reports.Strategies;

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

    public HorizontalAlignment GetColumnHorizontalAlignment(int columnIndex)
    {
        return columnIndex == 1 ? HorizontalAlignment.Left : HorizontalAlignment.Center;
    }


    public bool ShouldShowMunicipio(int columnIndex)
    {
        return columnIndex == 2;
    }

    public string CellNameMerge() => "C2";

    public string ColumsToCenter() => "A";

}
