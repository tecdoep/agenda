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
public class TipoApoyoController(IDbRepositoryManager repositoryManager, ILogger<TipoApoyoController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<TipoApoyoController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "tipoapoyos";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoApoyo.List")]
    public async Task<ActionResult<IEnumerable<TipoApoyo>>> Index()
    {
        var list = await _repositoryManager.TipoApoyoRepository.GetAll();
        return Ok(list);
    }

    [HttpPost]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoApoyo.Create")]
    public async Task<ActionResult<TransactionEN>> Create([FromBody] TipoApoyoUpdateDto tipoApoyo)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        if (string.IsNullOrEmpty(tipoApoyo.Nombre))
        {
            return BadRequest("El tipo de apoyo no puede estar vacío.");
        }

        var tipoApoyoEntity = new TipoApoyo { Nombre = tipoApoyo.Nombre, Userid_created_at = int.Parse(idUserAuth ?? "0") };

        var resp = await _repositoryManager.TipoApoyoRepository.Insert(tipoApoyoEntity);

        if (!resp.Success)
        {
            _logger.LogInformation("Ocurrio un error al crear el tipo de apoyo:{tipoApoyo}", tipoApoyo);
            return BadRequest(new { message = resp.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(resp);
    }

    [HttpPut("{id:int}")]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoApoyo.Update")]
    public async Task<ActionResult<TransactionEN>> Update(int id, [FromBody] TipoApoyoUpdateDto tipoApoyo)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        if (string.IsNullOrEmpty(tipoApoyo.Nombre))
        {
            return BadRequest("El tipo de apoyo no puede estar vacío.");
        }

        var tipoApoyoEntity = new TipoApoyo { Id = id, Nombre = tipoApoyo.Nombre, Userid_updated_at = int.Parse(idUserAuth ?? "0") };

        var resp = await _repositoryManager.TipoApoyoRepository.Update(tipoApoyoEntity);

        if (!resp.Success)
        {
            _logger.LogInformation("Ocurrio un error al actualizar el tipo de apoyo:{tipoApoyo}", tipoApoyo);
            return BadRequest(new { message = resp.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(resp);
    }

    [HttpDelete("{id:int}")]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.TipoApoyo.Delete")]
    public async Task<ActionResult<TransactionEN>> Delete(int id)
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        var existing = await _repositoryManager.TipoApoyoRepository.GetById(id);

        if (existing == null) {
            return NotFound(new { message = $"El tipo de apoyo no existe." });
        }        

        var resp = await _repositoryManager.TipoApoyoRepository.Delete(id);

        if (!resp.Success)
        {
            _logger.LogInformation("Ocurrio un error al eliminar el tipo de apoyo:{tipoApoyo}", existing.Nombre);
            return BadRequest(new { message = resp.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(resp);
    }

}
