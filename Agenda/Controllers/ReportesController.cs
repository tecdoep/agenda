using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Interfaces.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportesController(IReportService reportService) : ControllerBase
{
    private readonly IReportService _reportService = reportService;

    [HttpPost]
    [RequestSizeLimit(100_000_000)]
    public async Task<IActionResult> Generar([FromBody] ReportRequest req, CancellationToken ct)
    {
        var idUserAuth = User.FindFirst("id")?.Value;
        var (content, contentType, fileName) = await _reportService.GenerateReportAsync(idUserAuth ?? "0", req, ct);
        Response.Headers.ContentDisposition = $"attachment; filename=\"{fileName}\"";
        return File(content, contentType, fileName, enableRangeProcessing: false);
    }
}
