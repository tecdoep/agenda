using Agenda.Dtos;
using Agenda.Interfaces.Repository;
using Agenda.Interfaces.Service;
using Agenda.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IDbRepositoryManager repositoryManager, IJwtService jwtService, ILogger<UserController> logger, IOutputCacheStore outputCacheStore) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly IJwtService _jwtService = jwtService;
    private readonly ILogger<UserController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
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
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Register([FromBody] Usuario usuario)
    {
        var data = await _repositoryManager.UsuarioRepository.InsertUser(usuario);

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(data);
    }

    [HttpPut("{id:int}")]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> Update(int id, [FromBody] Usuario usuario)
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var usuarioExist = await _repositoryManager.UsuarioRepository.GetById(id);

        if (usuarioExist == null)
        {
            _logger.LogInformation("al intentar actualizar el usuario con el id:{id} no se encontró en la base de datos", id);
            return NotFound();
        }

        var result = await _repositoryManager.UsuarioRepository.UpdateUser(usuario, usuarioExist);

        if (!result.Success)
        {
            _logger.LogInformation("Ocurrio un error al actualizar el usuario: {usuario}", usuario);
            return StatusCode(500, "Error al actualizar el evento.");
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);
        return Ok(result);
    }

    [HttpGet, Authorize]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> GetAllUsers()
    {
        var list = await _repositoryManager.UsuarioRepository.GetAll();
        return Ok(list);
    }
    [HttpGet("logged"), Authorize]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> GetLoggedUser()
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var list = await _repositoryManager.UsuarioRepository.GetById(Int32.Parse(idUserAuth));
        return Ok(list);
    }

    [HttpPut("profile"), Authorize]
    [OutputCache(Tags = [_cacheTag])]
    public async Task<IActionResult> UpdateProfile([FromBody] UserProfile perfil)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUserAuth = User.FindFirst("id")?.Value;
        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        var userId = int.Parse(idUserAuth);
        var result = await _repositoryManager.UsuarioRepository.UpdateProfile(userId, perfil);

        if (!result.Success)
        {
            _logger.LogError("Error al actualizar perfil del usuario {UserId}: {Message}", userId, result.Message);
            return StatusCode(500, new { error = "Error al actualizar el perfil", details = result.Message });
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        _logger.LogInformation("Perfil actualizado exitosamente para el usuario {UserId}", userId);
        return Ok(result);
    }


}
