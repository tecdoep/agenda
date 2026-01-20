using Agenda.Core.Interfaces.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TipoVestimentaController(IDbRepositoryManager repositoryManager, ILogger<TipoVestimentaController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<TipoVestimentaController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "estados";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Index()
    {
        var list = await _repositoryManager.TipoVestimentaRepository.GetAll();
        return Ok(list);
    }
}