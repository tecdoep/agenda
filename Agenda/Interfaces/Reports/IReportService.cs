using Agenda.Dtos;

namespace Agenda.Interfaces.Reports;

public interface IReportService
{
    Task<(byte[] content, string contentType, string fileName)> GenerateReportAsync(string userId,ReportRequest req, CancellationToken ct = default);
}