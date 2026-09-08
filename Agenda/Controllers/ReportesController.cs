using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Interfaces.Service;
using Agenda.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportesController(IReportService reportService, ISeguimientoService seguimientoService, ILogger<SeguimientoController> logger) : ControllerBase
{
    private readonly IReportService _reportService = reportService;
    private readonly ISeguimientoService _seguimientoService = seguimientoService;
    private readonly ILogger<SeguimientoController> _logger = logger;

    [HttpPost]
    [RequestSizeLimit(100_000_000)]
    [HasPermission("Form.Reportes.Concentrados")]
    public async Task<IActionResult> Generar([FromBody] ReportRequest req, CancellationToken ct)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var (content, contentType, fileName) = await _reportService.GenerateReportAsync(idUserAuth ?? "0", req, ct);

        Response.Headers.ContentDisposition = $"attachment; filename=\"{fileName}\"";
        return File(content, contentType, fileName, enableRangeProcessing: false);
    }

    [HttpGet("evento/{eventoId}&format={format}")]
    [HasPermission("Form.Reportes.Eventos")]
    public async Task<IActionResult> GenerarReporteEvento(int eventoId, ReportFormat format, CancellationToken ct)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var eventoConSeguimientos = await _seguimientoService.GetByEventoId(eventoId, idUserAuth) ?? throw new Exception("No se encontró el evento con seguimientos");

        var (content, contentType, fileName) = await _reportService.GenerateReportByEventoIdAsync(eventoConSeguimientos, format, ct);

        Response.Headers.ContentDisposition = $"attachment; filename=\"{fileName}\"";
        return File(content, contentType, fileName, enableRangeProcessing: false);
    }

    [HttpPost("concentrado/seguimientos")]
    [HasPermission("Form.Reportes.Seguimientos")]
    public async Task<IActionResult> GenerarReporteSeguimientos([FromBody] ReportSeguimientoRequest req, CancellationToken ct)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var (content, contentType, fileName) = await _reportService.GenerateReportSeguimientosAsync(idUserAuth, req, ReportFormat.Excel, ct);

        Response.Headers.ContentDisposition = $"attachment; filename=\"{fileName}\"";
        return File(content, contentType, fileName, enableRangeProcessing: false);
    }

}
