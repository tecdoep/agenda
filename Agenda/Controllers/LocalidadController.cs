using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocalidadController(IDbRepositoryManager repositoryManager, ILogger<LocalidadController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<LocalidadController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "localidades";

    [HttpGet("{idMunicipio:int}")]
    [OutputCache(Tags = [_cacheTag], Duration = 86400)]
    public async Task<ActionResult<IEnumerable<Localidad>>> FilterByIdMunicipio(int idMunicipio)
    {
        var list = await _repositoryManager.LocalidadRepository.FilterById(idMunicipio);
        return Ok(list);
    }
    
}
