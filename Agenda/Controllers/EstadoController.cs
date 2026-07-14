using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstadoController(IDbRepositoryManager repositoryManager, ILogger<EstadoController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<EstadoController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "estados";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag], Duration = 86400)]

    public async Task<ActionResult<IEnumerable<Estado>>> Index()
    {
        var list = await _repositoryManager.EstadoRepository.GetAll();
        return Ok(list);
    }
}
