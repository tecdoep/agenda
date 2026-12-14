using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TipoPersonaController(IDbRepositoryManager repositoryManager, ILogger<TipoPersonaController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<TipoPersonaController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "tipopersonas";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoPersona.List")]
    public async Task<ActionResult<IEnumerable<TipoPersona>>> Index()
    {
        var list = await _repositoryManager.TipoPersonaRepository.GetAll();
        return Ok(list);
    }

    [HttpPost]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoPersona.Create")]
    public async Task<ActionResult<TransactionEN>> Create([FromBody] TipoPersonaCreateUpdateDto tipoPersona)
    {
        var idUserAuth = User.FindFirst("id")?.Value;
        
        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        if (string.IsNullOrEmpty(tipoPersona.Nombre))
        {
            return BadRequest("El tipo de persona no puede estar vacío.");
        }

        var tipoPersonaEntity = new TipoPersona { Nombre = tipoPersona.Nombre, Userid_created_at = int.Parse(idUserAuth ?? "0") };

        var resp = await _repositoryManager.TipoPersonaRepository.Insert(tipoPersonaEntity);

        if (!resp.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el tipo de persona:{tipoPersona}", tipoPersona);
            return BadRequest(new { message = resp.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(resp);
    }

    [HttpPut("{id:int}")]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoPersona.Update")]
    public async Task<ActionResult<TransactionEN>> Update(int id, [FromBody] TipoPersonaCreateUpdateDto tipoPersona)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        if (string.IsNullOrEmpty(tipoPersona.Nombre))
        {
            return BadRequest("El tipo de persona no puede estar vacío.");
        }

        var tipoPersonaEntity = new TipoPersona { Id = id, Nombre = tipoPersona.Nombre, Userid_updated_at = int.Parse(idUserAuth ?? "0") };

        var resp = await _repositoryManager.TipoPersonaRepository.Update(tipoPersonaEntity);

        if (!resp.Success)
        {
            _logger.LogInformation("Ocurrio un error al actualizar el tipo de persona:{tipoPersona}", tipoPersona);
            return BadRequest(new { message = resp.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(resp);
    }

    [HttpDelete("{id:int}")]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoPersona.Delete")]
    public async Task<ActionResult<TransactionEN>> Delete(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        var existing = await _repositoryManager.TipoPersonaRepository.GetById(id);

        if (existing == null)
        {
            return NotFound(new { message = $"El tipo de persona no existe." });
        }

        var resp = await _repositoryManager.TipoPersonaRepository.Delete(id);

        if (!resp.Success)
        {
            _logger.LogInformation("Ocurrio un error al eliminar el tipo de persona:{tipoPersona}", existing.Nombre);
            return BadRequest(new { message = resp.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(resp);
    }

}