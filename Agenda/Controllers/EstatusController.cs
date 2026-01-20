using Agenda.Core.Interfaces.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstatusController(IDbRepositoryManager repositoryManager, ILogger<EstadoController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<EstadoController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "estatus";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Index()
    {
        var list = await _repositoryManager.EstatusRepository.GetAll();
        return Ok(list);
    }


}
