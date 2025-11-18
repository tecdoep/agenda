using Agenda.Dtos;
using Agenda.Interfaces.Repository;
using Agenda.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IDbRepositoryManager repositoryManager, IJwtService jwtService, ILogger<UserController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    IDbRepositoryManager _repositoryManager = repositoryManager;
    IJwtService _jwtService = jwtService;
    ILogger<UserController> _logger = logger;
    IOutputCacheStore _outputCacheStore = outputCacheStore;
    private const string _cacheTag = "users";

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] Login login)
    {

        var user = await _repositoryManager.UsuarioRepository.GetByUserName(login.Usuario);
        if (user == null)
        {
            _logger.LogInformation("Intento de inicio de sesión fallido para el usuario: {Usuario}", login.Usuario);
            return Unauthorized(new { error = "Credenciales inválidas" });
        }
        bool ValidPassword = BCrypt.Net.BCrypt.Verify(login.Password, user.Contraseña);

        if (!ValidPassword)
        {
            _logger.LogInformation("Contraseña incorrecta para el usuario: {Usuario}", login.Usuario);
            return Unauthorized(new { error = "Credenciales inválidas" });
        }

        var token = _jwtService.GenerateToken(user);
        var expiresIn = DateTime.Now.AddMinutes(Convert.ToDouble(480));

        return Ok(new { Token = token, id = user.id, expires_in = expiresIn });

    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UsuarioRegistro usuario)
    {
        var data = await _repositoryManager.UsuarioRepository.InsertUser(usuario);
        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(data);
    }

    [HttpGet, Authorize]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> GetAllUsers()
    {
        var list = await _repositoryManager.UsuarioRepository.GetAll();
        return Ok(list);
    }
}
