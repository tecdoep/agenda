using Agenda.Interfaces.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MunicipioController(IDbRepositoryManager repositoryManager, ILogger<MunicipioController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    IDbRepositoryManager _repositoryManager = repositoryManager;
    ILogger<MunicipioController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "municipios";

    [HttpGet("{idEstado:int}")]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> FilterByIdEstado(int idEstado)
    {
        var list = await _repositoryManager.MunicipioRepository.FilterById(idEstado);
        return Ok(list);
    }
}