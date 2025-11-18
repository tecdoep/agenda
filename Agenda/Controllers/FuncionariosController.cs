using Agenda.Interfaces.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FuncionariosController(IDbRepositoryManager repositoryManager, ILogger<FuncionariosController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    IDbRepositoryManager _repositoryManager = repositoryManager;
    ILogger<FuncionariosController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "funcionarios";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Index()
    {
        var list = await _repositoryManager.FuncionarioRepository.GetAll();
        return Ok(list);
    }

}
