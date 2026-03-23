using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class EventosController(
    ILogger<EventosController> logger,
    IOutputCacheStore outputCacheStore,
    IEventoService eventoService
    ) : ControllerBase
{

    private readonly IEventoService _eventoService = eventoService;

    ILogger<EventosController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "eventos";
    private const string _cacheTagProximos = "eventosproximos";


    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Index()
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
    [OutputCache(Tags = [_cacheTagProximos])]
    public async Task<IActionResult> FilterByTwoDays()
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
    public async Task<IActionResult> FuncionariosGestion()
    {
        var list = await _eventoService.ObtenerFuncionariosGestion();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "";

        var evento = await _eventoService.GetById(id, idUserAuth);

        if (evento == null)
        {
            return NotFound();
        }

        return Ok(evento);

    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EventoCreateDto dto)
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

        return Ok(result);

        /*

        var evento = dto.ToModel();

        var result = await _repositoryManager.EventoRepository.Insert(evento);

        if (!result.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el evento:{evento}", evento);
            return StatusCode(500, "Error al crear el evento.");
        }

        var agendaIds = await _repositoryManager.EventoGestionRepository.SetAgendaGestion(dto);

        await _repositoryManager.EventoGestionRepository.SetFuncionariosGestion(result.Id, dto.FuncionariosGestionIds, agendaIds);

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        try
        {
            var vestimenta = await _repositoryManager.TipoVestimentaRepository.GetById(evento.tipo_vestimenta ?? 0);
            evento.vestimenta = vestimenta?.tipo_vestimenta ?? "";
            await _eventoNotificationService.NotificarEventoCreado(result.Id, evento);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar la notificación del evento creado {EventoId}", result.Id);
        }

        var newevento = await Details(result.Id);

        return Ok(newevento);
        */
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EventoUpdateDto dto)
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

        return Ok(result);

        /*
        var eventoExist = await _repositoryManager.EventoRepository.GetById(id, idUserAuth);

        if (eventoExist == null)
        {
            _logger.LogInformation("al intentar actualizar el evento con el id:{id} no se encontró en la base de datos", id);
            return NotFound();
        }

        dto.IdEvento = id;
        var evento = dto.ToModel();
        var result = await _repositoryManager.EventoRepository.Update(evento, eventoExist);

        if (!result.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el evento:{evento}", evento);
            return StatusCode(500, "Error al crear el evento.");
        }

        var funcionariosActuales = await _repositoryManager.EventoGestionRepository.GetFuncionariosByEvent(id);

        var funcionariosActualesIds = funcionariosActuales
            .Select(uf => uf.FuncionarioId)
            .OrderBy(id => id)
            .ToList();
        var agendaIds = funcionariosActuales
            .Select(uf => uf.AgendaId)
            .OrderBy(id => id)
            .ToList();

        var nuevosFuncionariosIds = dto.FuncionariosGestionIds.OrderBy(id => id).ToList();

        if (!funcionariosActualesIds.SequenceEqual(nuevosFuncionariosIds) && dto.FuncionariosGestionIds.Count != 0)
        {
            await _repositoryManager.EventoGestionRepository.DeleteAgendaGestion(agendaIds);
            await _repositoryManager.EventoGestionRepository.DeleteFuncionariosByEvent(id);

            var resultFun = await _repositoryManager.EventoGestionRepository.SetFuncionariosGestion(id, dto.FuncionariosGestionIds, agendaIds);
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        try
        {
            var vestimenta = await _repositoryManager.TipoVestimentaRepository.GetById(evento.tipo_vestimenta ?? 0);
            evento.vestimenta = vestimenta?.tipo_vestimenta ?? "";
            await _eventoNotificationService.NotificarEventoActualizado(result.Id, evento);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar la notificación del evento actualizado {EventoId}", result.Id);
        }

        return Ok(result);
        */
    }

    [HttpDelete("{id:int}"), Authorize]
    public async Task<IActionResult> Delete(int id) { 
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var result = await _eventoService.Delete(id, idUserAuth);
        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }
        return Ok(result);
    }

    [HttpPut("estatus/{id:int}"), Authorize]
    public async Task<IActionResult> Estatus(int id, [FromBody] EstatusUpdateDto dto)
    {

        var idUserAuth = User.FindFirst("id")?.Value ?? "0";

        var result = await _eventoService.UpdateEstatus(id, idUserAuth, dto);

        if (!result.Success)
        {
            if (result.Message == "Estatus no encontrado")
            {
                return NotFound(new { message = result.Message });
            }
            return BadRequest(new { message = result.Message });
        }

        return Ok(result);

        /*
                                                                                     * 
        var estatus = await _repositoryManager.EstatusRepository.GetById(id);

        if (estatus == null)
        {
            _logger.LogInformation("al intentar actualizar el evento, debido a que el estatus con el id:{id} no se encontró en la base de datos", id);
            return NotFound();
        }

        foreach (var eventoId in dto.IdsEventos)
        {
            var eventoExist = await _repositoryManager.EventoRepository.GetById(eventoId, idUserAuth);

            if (eventoExist == null)
            {
                _logger.LogInformation("al intentar actualizar el evento con el id:{id} no se encontró en la base de datos", eventoId);
                continue;
            }

            eventoExist.idEstatus = id;

            var resultEstatus = await _repositoryManager.EventoRepository.UpdateEstatus(eventoExist.id_evento, id);

            if (!resultEstatus.Success)
            {
                _logger.LogInformation("Ocurrio un error al actualizar el estatus del evento con id:{eventoId}", eventoId);
            }
        }

        return Ok(new TransactionEN { Message = "Estatus Actualizado con éxito", Success = true, Id = 0 });*/
    }

    /*
    [HttpGet("{id:int}/seguimiento")]
    public async Task<IActionResult> DetalleSeguimiento(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "";

        var evento = await _eventoService.GetById(id, idUserAuth);

        if (evento == null)
        {
            return NotFound();
        }

        return Ok(evento);

    }
    */
}
