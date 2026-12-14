using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Agenda.Security;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class EventosController(
    ILogger<EventosController> logger,
    IOutputCacheStore outputCacheStore,
    IEventoService eventoService,
    IEventoGestionManager gestionManager
    ) : ControllerBase
{

    private readonly IEventoService _eventoService = eventoService;
    private readonly IEventoGestionManager _gestionManager = gestionManager;

    ILogger<EventosController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "eventos";
    private const string _cacheTagProximos = "eventosproximos";
    private const string _cacheTagFuncionarios = "funcionarios";

    private async Task InvalidarCacheEventos()
    {
        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);
        await _outputCacheStore.EvictByTagAsync(_cacheTagProximos, default);
    }

    [HttpGet]
    [OutputCache(Tags = [_cacheTag], PolicyName = "UserPolicy")]
    [HasPermission("Form.Eventos.All")]
    public async Task<ActionResult<IEnumerable<EventoResponseDto>>> Index()
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogInformation("No se pudo obtener el id del usuario autenticado.");
            return Unauthorized();
        }

        var eventos = await _eventoService.LoadAllEvents(idUserAuth);

        return Ok(eventos);

    }

    [HttpGet("TodayAndTwoDays")]
    [OutputCache(Tags = [_cacheTagProximos], PolicyName = "UserPolicy")]
    [HasPermission("Form.Eventos.Dashboard")]
    public async Task<ActionResult<IEnumerable<EventoResponseDto>>> FilterByTwoDays()
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogInformation("No se pudo obtener el id del usuario autenticado.");
            return Unauthorized();
        }

        var eventos = await _eventoService.LoadTodayAndTwoDays(idUserAuth);

        return Ok(eventos);
    }

    [HttpGet("funcionarios")]
    [OutputCache(Tags = [_cacheTagFuncionarios], PolicyName = "UserPolicy")]
    public async Task<ActionResult<IEnumerable<FuncionarioGestion>>> FuncionariosGestion()
    {
        var list = await _gestionManager.ObtenerFuncionariosGestionAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    [HasPermission("Form.Eventos.Detail")]
    public async Task<ActionResult<EventoResponseDto>> Details(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "";

        var evento = await _eventoService.GetById(id, idUserAuth);

        if (evento == null)
        {
            return NotFound();
        }

        return evento;
    }

    [HttpPost]
    [HasPermission("Form.Eventos.Create")]
    public async Task<ActionResult<TransactionEN<EventoResponseDto>>> Create([FromBody] EventoCreateDto dto)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "";

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _eventoService.Create(dto, idUserAuth);

        if (!result.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el evento:{NombreEvento}", dto.NombreEvento);
            return BadRequest(new { message = result.Message });
        }

        await InvalidarCacheEventos();

        return result;
    }

    [HttpPut("{id:int}")]
    [HasPermission("Form.Eventos.Update")]
    public async Task<ActionResult<TransactionEN<EventoResponseDto>>> Update(int id, [FromBody] EventoUpdateDto dto)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";

        var result = await _eventoService.Update(id, dto, idUserAuth);

        if (result.Data == null)
        {
            return NotFound(new { message = result.Message });
        }

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        await InvalidarCacheEventos();

        return result;
    }

    [HttpDelete("{id:int}"), Authorize]
    [HasPermission("Form.Eventos.Delete")]
    public async Task<ActionResult<TransactionEN>> Delete(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var result = await _eventoService.Delete(id, idUserAuth);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        await InvalidarCacheEventos();

        return result;
    }

    [HttpPut("estatus/{id:int}"), Authorize]
    public async Task<ActionResult<TransactionEN>> Estatus(int id, [FromBody] EstatusUpdateDto dto)
    {

        var idUserAuth = User.FindFirst("id")?.Value ?? "0";

        var result = await _eventoService.UpdateEstatus(id, idUserAuth, dto);

        if (!result.Success)
        {
            if (result.Message == "Estatus no encontrado")            
                return NotFound(new { message = result.Message });
            
            return BadRequest(new { message = result.Message });
        }

        await InvalidarCacheEventos();

        return result;

    }

}
