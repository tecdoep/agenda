using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolController(IDbRepositoryManager repositoryManager, ILogger<RolController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<RolController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "roles";

    [HttpGet]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.Roles.List")]
    public async Task<ActionResult<IEnumerable<Rol>>> Index()
    {
        var list = await _repositoryManager.RolRepository.GetAll(); 
        return Ok(list);
    }
}
