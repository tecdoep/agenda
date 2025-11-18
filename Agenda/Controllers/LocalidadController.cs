using Agenda.Interfaces.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocalidadController(IDbRepositoryManager repositoryManager, ILogger<LocalidadController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    IDbRepositoryManager _repositoryManager = repositoryManager;
    ILogger<LocalidadController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "localidades";

    [HttpGet("{idMunicipio:int}")]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> FilterByIdMunicipio(int idMunicipio)
    {
        var list = await _repositoryManager.LocalidadRepository.FilterById(idMunicipio);
        return Ok(list);
    }
    
}
