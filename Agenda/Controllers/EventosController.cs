using Agenda.Interfaces.Repository;
using Agenda.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]

public class EventosController(IDbRepositoryManager repositoryManager, ILogger<EventosController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    ILogger<EventosController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "eventos";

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
        var list = await _repositoryManager.EventoRepository.GetAll(idUserAuth);
        return Ok(list);
    }

    [HttpGet("TodayAndTwoDays")]
    public async Task<IActionResult> FilterByTwoDays()
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var list = await _repositoryManager.EventoRepository.GetTodayTomorroAndTwoDays(idUserAuth);
        return Ok(list);
    }

    [HttpGet("funcionarios")]
    public async Task<IActionResult> FuncionariosGestion()
    {
        var list = await _repositoryManager.EventoRepository.FuncionariosGestion();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "";
        var evento = await _repositoryManager.EventoRepository.GetById(id, idUserAuth);
        if (evento == null)
        {
            return NotFound();
        }
        return Ok(evento);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Evento evento)
    {
        var result = await _repositoryManager.EventoRepository.Insert(evento);
        if (!result.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el evento:{evento}", evento);
            return StatusCode(500, "Error al crear el evento.");
        }
        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);
        return Ok(result);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Evento evento)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var eventoExist = await _repositoryManager.EventoRepository.GetById(id, idUserAuth);
        if (eventoExist == null)
        {
            _logger.LogInformation("al intentar actualizar el evento con el id:{id} no se encontró en la base de datos", id);
            return NotFound();
        }

        var result = await _repositoryManager.EventoRepository.Update(evento, eventoExist);
        if (!result.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el evento:{evento}", evento);
            return StatusCode(500, "Error al crear el evento.");
        }
        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);
        return Ok(result);
    }

}
