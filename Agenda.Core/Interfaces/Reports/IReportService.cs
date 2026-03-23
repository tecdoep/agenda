using Agenda.Core.Dtos.Reporte;

namespace Agenda.Core.Interfaces.Reports;

public interface IReportService
{
    Task<(byte[] content, string contentType, string fileName)> GenerateReportAsync(string userId,ReportRequest req, CancellationToken ct = default);
}