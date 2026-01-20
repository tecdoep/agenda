using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;

namespace Agenda.Core.Reports.Strategies;

public static class ReportTableStrategyFactory
{
    private static readonly Dictionary<TipoReporte, IReportTableStrategy> _strategies = new()
    {
        [TipoReporte.Actividades] = new ActividadesTableStrategy(),
        [TipoReporte.General] = new GeneralTableStrategy(),
        [TipoReporte.Agenda] = new AgendaTableStrategy()
    };

    public static IReportTableStrategy GetStrategy(TipoReporte tipoReporte)
    {
        if (_strategies.TryGetValue(tipoReporte, out var strategy))
            return strategy;

        throw new ArgumentException($"Tipo de reporte no soportado: {tipoReporte}", nameof(tipoReporte));
    }
}
