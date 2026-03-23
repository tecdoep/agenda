using Agenda.Core.Enums;

namespace Agenda.Core.Dtos.Reporte;

public class ReportRequest
{
    public ReportPeriod? Period { get; set; }          // Day, Week, Month
    public ReportFormat Format { get; set; }         // Word, Excel, Pdf
    public TipoReporte TipoReporte { get; set; } // Actividades, Mensual, General
    // filtros opcionales
    public int? IdEstado { get; set; }
    public int[]? IdMpio { get; set; }
    public int? IdLocalidad { get; set; }
    public string? Search { get; set; }
    // opcionales para rango personalizado (si se proporcionan se usan en lugar de Period)
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    // paginación (opcional)
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 1000;
}