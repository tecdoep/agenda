using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/eventos/{eventoId:int}/[controller]")]
[Authorize]
public class SeguimientoController(ISeguimientoService seguimientoService, ILogger<SeguimientoController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly ISeguimientoService _seguimientoService = seguimientoService;
    private readonly ILogger<SeguimientoController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "seguimientos";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.Seguimiento.Evento")]
    public async Task<ActionResult<EventoConSeguimientosDto>> GetByEvento(int eventoId)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var eventoConSeguimientos = await _seguimientoService.GetByEventoId(eventoId, idUserAuth);

        if (eventoConSeguimientos == null)
        {
            return NotFound(new { message = "Evento no autorizado o no encontrado" });
        }

        return eventoConSeguimientos;
    }

    [HttpGet("{id:int}")]
    [HasPermission("Form.Seguimiento.Detail")]
    public async Task<ActionResult<Seguimiento>> GetById(int eventoId, int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var seguimiento = await _seguimientoService.GetByIdWithDetails(id, idUserAuth);

        if (seguimiento == null)
        {
            return NotFound(new { message = "Seguimiento no encontrado" });
        }

        return seguimiento;
    }

    [HttpPost]
    [HasPermission("Form.Seguimiento.Create")]
    public async Task<ActionResult<EventoConSeguimientosDto>> Create(int eventoId, [FromForm] SeguimientoCreateDto seguimientoDto)
    {
        var idUserAuth = User.FindFirst("id")?.Value;
        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var result = await _seguimientoService.Create(eventoId, seguimientoDto, idUserAuth);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        var seguimientoCreado = await _seguimientoService.GetByEventoId(eventoId, idUserAuth);

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(seguimientoCreado);
    }

    [HttpPut("{idseguimiento:int}")]
    [HasPermission("Form.Seguimiento.Update")]
    public async Task<ActionResult<EventoConSeguimientosDto>> Update(int eventoId, int idseguimiento, [FromForm] SeguimientoUpdateDto seguimientoDto)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var result = await _seguimientoService.Update(idseguimiento, seguimientoDto, idUserAuth);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        var seguimientoActualizado = await _seguimientoService.GetByEventoId(eventoId, idUserAuth);
              
        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(seguimientoActualizado);
    }

    [HttpGet("uploads/{idSeguimiento}/{namefile}")]
    [HasPermission("Form.Seguimiento.Uploads")]
    public async Task<IActionResult> GetUploadFile(int idSeguimiento, string namefile)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var archivo = await _seguimientoService.GetImage(idSeguimiento, namefile);

        if (archivo == null) return NotFound();

        return File(archivo.Contenido, archivo.ContentType, archivo.Nombre);
    }
}
