using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;

namespace Agenda.Core.Reports.Strategies;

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
    public HorizontalAlignment GetColumnHorizontalAlignment(int columnIndex)
    {
        return columnIndex == 1 ? HorizontalAlignment.Left : HorizontalAlignment.Center;
    }

    public bool ShouldShowMunicipio(int columnIndex)
    {
        return columnIndex == 2;
    }
    public string CellNameMerge() => "D2";

    public string ColumsToCenter() => "A,C";
}
