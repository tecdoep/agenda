using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Controllers;

[ApiController]
[Route("api/eventos/{eventoId:int}/[controller]")]
[Authorize]
public class SeguimientoController(ISeguimientoService seguimientoService, ILogger<SeguimientoController> logger) : ControllerBase
{
    private readonly ISeguimientoService _seguimientoService = seguimientoService;
    private readonly ILogger<SeguimientoController> _logger = logger;

    [HttpGet]
    public async Task<IActionResult> GetByEvento(int eventoId)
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

        return Ok(eventoConSeguimientos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int eventoId, int id)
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

        return Ok(seguimiento);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int eventoId, [FromForm] SeguimientoCreateDto seguimientoDto)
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

        return Ok(result);
    }

    [HttpPut("{idseguimiento:int}")]
    public async Task<IActionResult> Update(int eventoId, int idseguimiento, [FromForm] SeguimientoUpdateDto seguimientoDto)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogWarning("No se pudo obtener el id del usuario autenticado");
            return Unauthorized();
        }

        var result = await _seguimientoService.Update(idseguimiento, seguimientoDto);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);
    }

    [HttpGet("uploads/{idSeguimiento}/{namefile}")]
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
