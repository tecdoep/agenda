using Agenda.Core.Dtos.Evento;
using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Db.Repositories;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SeguimientosController(
    ILogger<EventosController> logger,
    IOutputCacheStore outputCacheStore,
    IEventoService eventoService    
) : ControllerBase
{
    private readonly IEventoService _eventoService = eventoService;    


    ILogger<EventosController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "seguimientos";


    [HttpGet]
    [OutputCache(Tags = [_cacheTag], PolicyName = "UserPolicy")]
    public async Task<ActionResult<EventoConEstatusSeguimientosDto>> Index()
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogInformation("No se pudo obtener el id del usuario autenticado.");
            return Unauthorized();
        }

        var eventos = await _eventoService.LoadByFunSeguimiento(idUserAuth);

        return Ok(eventos);

    }
    [HttpPost("asignados")]
    public async Task<ActionResult> GetSeguimientoAsignados([FromBody] ReportRequest req)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogInformation("No se pudo obtener el id del usuario autenticado.");
            return Unauthorized();
        }
        var eventos = await _eventoService.GetFilteredSeguimiento(idUserAuth, req);        

        return Ok(eventos);
    }
}
