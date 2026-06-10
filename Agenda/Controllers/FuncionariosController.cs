using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Agenda.Core.Models;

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
    private const string _cacheTagByUserAuth = "funcionarios_by_user_auth";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]    
    public async Task<ActionResult<IEnumerable<Funcionario>>> Index()
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogInformation("No se pudo obtener el id del usuario autenticado.");
            return Unauthorized();
        }

        var funcionarios = await _repositoryManager.FuncionarioRepository.GetAll();
        return Ok(funcionarios.ToSimpleDtoList());
    }

    [HttpGet("ByUserAuth")]
    [OutputCache(Tags = [_cacheTagByUserAuth])]
    public async Task<ActionResult<IEnumerable<Funcionario>>> GetByUserAuth()
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (idUserAuth == null)
        {
            _logger.LogInformation("No se pudo obtener el id del usuario autenticado.");
            return Unauthorized();
        }

        var funcionarios = await _repositoryManager.FuncionarioRepository.GetByUserId(int.Parse(idUserAuth));
        return Ok(funcionarios.ToSimpleDtoList());
    }

}
