using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MunicipioController(IDbRepositoryManager repositoryManager, ILogger<MunicipioController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<MunicipioController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "municipios";

    [HttpGet("{idEstado:int}")]
    [OutputCache(Tags = [_cacheTag], Duration = 86400)]
    public async Task<ActionResult<IEnumerable<Municipio>>> FilterByIdEstado(int idEstado)
    {
        var list = await _repositoryManager.MunicipioRepository.FilterById(idEstado);
        return Ok(list);
    }
}