using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;

namespace Agenda.Core.Reports.Strategies;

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
            evento.observaciones ?? ""
        ];
    }
    public HorizontalAlignment GetColumnHorizontalAlignment(int columnIndex)
    {
        return columnIndex == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Center;
    }

    public bool ShouldShowMunicipio(int columnIndex)
    {
        return false;
    }

    public string CellNameMerge() => "C2";

    public string ColumsToCenter() => "";
   
}
