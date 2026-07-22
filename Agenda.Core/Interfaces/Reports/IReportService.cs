using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Enums;

namespace Agenda.Core.Interfaces.Reports;

public interface IReportService
{
    Task<(byte[] content, string contentType, string fileName)> GenerateReportAsync(string userId, ReportRequest req, CancellationToken ct = default);
    Task<(byte[] content, string contentType, string fileName)> GenerateReportByEventoIdAsync(
        EventoConSeguimientosDto seguimientoDto,
        ReportFormat format,
        CancellationToken ct = default
    );
    Task<(byte[] content, string contentType, string fileName)> GenerateReportSeguimientosAsync(
        string userId,
        ReportSeguimientoRequest req,
        ReportFormat format,
        CancellationToken ct = default
    );
}