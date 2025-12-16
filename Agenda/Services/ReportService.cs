using Agenda.Dtos;
using Agenda.Enums;
using Agenda.Interfaces.Reports;
using Agenda.Interfaces.Repository;

namespace Agenda.Services;

public class ReportService(IReportGeneratorFactory factory, IDbRepositoryManager repositoryManager) : IReportService
{
    private readonly IReportGeneratorFactory _factory = factory;
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;

    public async Task<(byte[] content, string contentType, string fileName)> GenerateReportAsync(
        string userId,
        ReportRequest req,
        CancellationToken ct = default
    )
    {
        DateTime? from = req.From;
        DateTime? to = req.To;
        if (!from.HasValue && !to.HasValue)
        {
            var today = DateTime.Today;
            switch (req.Period)
            {
                case ReportPeriod.Today:
                    from = today;
                    to = today;
                    break;
                case ReportPeriod.Tomorrow:
                    from = today.AddDays(1);
                    to = today.AddDays(1);
                    break;
                case ReportPeriod.TwoDays:
                    from = today.AddDays(2);
                    to = today.AddDays(2);
                    break;
                case ReportPeriod.Week:
                    var diff = (int)today.DayOfWeek;
                    var startOfWeek = today.AddDays(-diff);
                    from = startOfWeek;
                    to = startOfWeek.AddDays(6);
                    break;
                case ReportPeriod.Month:
                    from = new DateTime(today.Year, today.Month, 1);
                    to = from.Value.AddMonths(1).AddDays(-1);
                    break;
            }
        }

        var eventos = await _repositoryManager.EventoRepository.GetFiltered(userId, req.IdEstado, req.IdMpio, req.IdLocalidad, req.Search, from, to, req.Page, req.PageSize);

        var generator = _factory.GetGenerator(req.Format);

        var bytes = await generator.GenerateAsync(eventos, req.TipoReporte, ct);

        var (contentType, ext) = req.Format switch
        {
            ReportFormat.Word => ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "docx"),
            ReportFormat.Excel => ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
            ReportFormat.Pdf => ("application/pdf", "pdf"),
            _ => ("application/octet-stream", "bin")
        };

        var fileName = $"report_{req.Format.ToString().ToLower()}_{DateTime.UtcNow:yyyyMMddHHmm}.{ext}";
        return (bytes, contentType, fileName);
    }
}