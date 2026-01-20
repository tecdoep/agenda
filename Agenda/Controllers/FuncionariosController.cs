using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FuncionariosController(IDbRepositoryManager repositoryManager, ILogger<FuncionariosController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<FuncionariosController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "funcionarios";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Index()
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var funcionarios = await _repositoryManager.FuncionarioRepository.GetAll();
        return Ok(funcionarios.ToSimpleDtoList());
    }

    [HttpGet("ByUserAuth")]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> GetByUserAuth()
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var funcionarios = await _repositoryManager.FuncionarioRepository.GetByUserId(int.Parse(idUserAuth));
        return Ok(funcionarios.ToSimpleDtoList());
    }

}
