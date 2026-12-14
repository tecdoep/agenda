using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Extensions;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace Agenda.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(
    IDbRepositoryManager repositoryManager,
    IJwtService jwtService,
    IRefreshTokenStore refreshTokenStore,
    ILogger<UserController> logger,
    IOutputCacheStore outputCacheStore,
    IPermisoCacheService permissonCacheService) : ControllerBase
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly IJwtService _jwtService = jwtService;
    private readonly IRefreshTokenStore _refreshTokenStore = refreshTokenStore;
    private readonly ILogger<UserController> _logger = logger;
    private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    private readonly IPermisoCacheService _permissionCacheService = permissonCacheService;
    private const string _cacheTag = "users";
    private const string _cacheTagLoggedInUser = "logged_user";

    [HttpPost("login")]
    [EnableRateLimiting("Login")]
    public async Task<IActionResult> Login([FromBody] Login login)
    {
        var user = await _repositoryManager.UsuarioRepository.GetByUserName(login.Usuario);

        if (user == null)
        {
            _logger.LogInformation("Intento de inicio de sesión fallido para el usuario: {Usuario}", login.Usuario);
            return Unauthorized(new { error = "Credenciales inválidas" });
        }

        bool ValidPassword = _repositoryManager.UsuarioRepository.ValidLoginPassword(login.Password, user.Contraseña!);

        if (!ValidPassword)
        {
            _logger.LogInformation("Contraseña incorrecta para el usuario: {Usuario}", login.Usuario);
            return Unauthorized(new { error = "Credenciales inválidas" });
        }

        //obtener los roles
        var roles = await _repositoryManager.RolRepository.GetRolesByUserId(int.Parse(user.id!.Value.ToString()));

        var accessToken = _jwtService.GenerateToken(user,roles.FirstOrDefault());
        var refreshToken = await _refreshTokenStore.CreateToken(user.id!.Value);
        var expiresIn = DateTime.UtcNow.AddHours(1);

        _logger.LogInformation("Inicio de sesión exitoso para el usuario: {Usuario}", login.Usuario);

        _permissionCacheService.ClearUserCachePermissions(user.id!.Value);

        return Ok(new
        {
            Token = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = expiresIn
        });

    }

    [HttpPost("refresh")]
    [EnableRateLimiting("Strict")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            return BadRequest(new { error = "Refresh token requerido" });
        }

        var storedToken = await _refreshTokenStore.GetToken(request.RefreshToken);

        if (storedToken == null || !storedToken.IsActive)
        {
            _logger.LogWarning("Intento de refresh con token inválido o expirado");
            return Unauthorized(new { error = "Refresh token inválido o expirado" });
        }

        var user = await _repositoryManager.UsuarioRepository.GetById(storedToken.UserId);

        if (user == null)
        {
            _logger.LogWarning("Usuario del refresh token no encontrado: {UserId}", storedToken.UserId);
            return Unauthorized(new { error = "Usuario no encontrado" });
        }

        await _refreshTokenStore.RevokeToken(storedToken.Token);

        var roles = await _repositoryManager.RolRepository.GetRolesByUserId(user.id!.Value);

        var newAccessToken = _jwtService.GenerateToken(user, roles.FirstOrDefault());
        var newRefreshToken = await _refreshTokenStore.CreateToken(user.id!.Value);

        _logger.LogInformation("Tokens renovados para usuario: {Usuario}", user.NombreUsuario);

        return Ok(new
        {
            Token = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = DateTime.UtcNow.AddHours(1)
        });
    }

    [HttpPost("logout"), Authorize]
    public async Task<IActionResult> Logout()
    {
        var idUserAuth = User.FindFirst("id")?.Value;

        if (!string.IsNullOrEmpty(idUserAuth))
        {
            await _refreshTokenStore.RevokeAllUserTokens(int.Parse(idUserAuth));
            _logger.LogInformation("Sesión cerrada para usuario {UserId}", idUserAuth);
        }

        return Ok(new { message = "Sesión cerrada correctamente" });
    }

    [HttpPost("register"), Authorize]
    [HasPermission("Form.Usuario.Register")]
    public async Task<ActionResult<TransactionEN>> Register([FromBody] UsuarioCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (await _repositoryManager.UsuarioRepository.ExisteLogin(dto.Login))
        {
            _logger.LogWarning("Intento de registro con login duplicado: {Login}", dto.Login);
            return BadRequest(new
            {
                error = $"La clave de usuario '{dto.Login}' ya está en uso"
            });
        }

        var usuario = dto.ToModel();

        var result = await _repositoryManager.UsuarioRepository.InsertUser(usuario);

        if (!result.Success)
        {
            _logger.LogWarning("Error al registrar usuario: {Message}", result.Message);
            return BadRequest(new { error = result.Message });
        }

        await _repositoryManager.UsuarioFuncionarioRepository.SetFuncionarios(result.Id, dto.FuncionariosIds);

        if (dto.RolesIds.Count > 0)
        {
            foreach (var rolId in dto.RolesIds)
            {
                var resultadoRol = await _repositoryManager.RolRepository.AsignarRolAUsuario(result.Id, rolId);

                if (!resultadoRol.Success)
                {
                    _logger.LogError("No se pudo asignar el rol {RolId} al usuario {UsuarioId}: {Message}",
                        rolId, result.Id, resultadoRol.Message);
                }
            }
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(result);
    }

    [HttpPut("{id:int}"), Authorize]
    [HasPermission("Form.Usuario.Update")]
    public async Task<ActionResult<TransactionEN>> Update(int id, [FromBody] UsuarioUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var usuarioExist = await _repositoryManager.UsuarioRepository.GetById(id);

        if (usuarioExist == null)
        {
            _logger.LogInformation("al intentar actualizar el usuario con el id:{id} no se encontró en la base de datos", id);
            return NotFound();
        }

        if (await _repositoryManager.UsuarioRepository.ExisteLogin(dto.Login, id))
        {
            _logger.LogWarning("Intento de actualizar con login duplicado: {Login}", dto.Login);
            return BadRequest(new
            {
                error = $"La clave de usuario '{dto.Login}' ya está en uso"
            });
        }

        var usuario = dto.ToModel();

        var result = await _repositoryManager.UsuarioRepository.UpdateUser(usuario, usuarioExist);

        if (!result.Success)
        {
            _logger.LogWarning("Ocurrio un error al actualizar el usuario: {usuario}", usuario);
            return BadRequest(new { error = result.Message });
        }

        var funcionariosActuales = await _repositoryManager.UsuarioFuncionarioRepository.GetByUserId(id);

        var funcionariosActualesIds = funcionariosActuales
            .Select(uf => uf.FuncionarioId)
            .OrderBy(id => id)
            .ToList();

        var nuevosFuncionariosIds = dto.FuncionariosIds.OrderBy(id => id).ToList();

        if (!funcionariosActualesIds.SequenceEqual(nuevosFuncionariosIds))
        {
            await _repositoryManager.UsuarioFuncionarioRepository.DeleteFuncionariosByUser(id);

            if (dto.FuncionariosIds.Any())
            {
                await _repositoryManager.UsuarioFuncionarioRepository.SetFuncionarios(id, dto.FuncionariosIds);
            }
        }

        if (dto.RolesIds.Count > 0)
        {
            var rolesActuales = await _repositoryManager.RolRepository.GetRolesByUserId(id);
            var rolesActualesIds = rolesActuales.Select(r => r.Id).ToList();
            var rolesNuevosIds = dto.RolesIds;
            var rolesAEliminar = rolesActualesIds.Except(rolesNuevosIds).ToList();
            var rolesANuevo = rolesNuevosIds.Except(rolesActualesIds).ToList();
            foreach (var rolId in rolesAEliminar)
            {
                var resultadoRol = await _repositoryManager.RolRepository.RemoverRolDeUsuario(id, rolId);
                if (!resultadoRol.Success)
                {
                    _logger.LogError("No se pudo remover el rol {RolId} del usuario {UsuarioId}: {Message}",
                        rolId, id, resultadoRol.Message);
                }
            }
            foreach (var rolId in rolesANuevo)
            {
                var resultadoRol = await _repositoryManager.RolRepository.AsignarRolAUsuario(id, rolId);
                if (!resultadoRol.Success)
                {
                    _logger.LogError("No se pudo asignar el rol {RolId} al usuario {UsuarioId}: {Message}",
                        rolId, id, resultadoRol.Message);
                }
            }
        }

        await _outputCacheStore.EvictByTagAsync(_cacheTag, default);

        return Ok(result);
    }

    [HttpGet, Authorize]
    [OutputCache(Tags = [_cacheTag])]
    [HasPermission("Form.Usuario.List")]
    public async Task<ActionResult<List<UsuarioResponseDto>>> GetAllUsers()
    {
        var users = await _repositoryManager.UsuarioRepository.GetAll();

        foreach (var user in users)
        {
            var userFun = await _repositoryManager.UsuarioFuncionarioRepository.GetByUserId(user.id!.Value);
            var roles = await _repositoryManager.RolRepository.GetRolesByUserId(user.id!.Value);
            user.rol = roles.FirstOrDefault()?.Id.ToString() ?? string.Empty;
            user.UsuarioFuncionarios = userFun;
        }

        return Ok(users.ToResponseDtoList());
    }

    [HttpGet("logged"), Authorize]
    [OutputCache(Tags = [_cacheTagLoggedInUser])]
    public async Task<ActionResult<UsuarioResponseDto>> GetLoggedUser()
    {
        var idUserAuth = User.FindFirst("id")?.Value ?? "0";
        var user = await _repositoryManager.UsuarioRepository.GetById(Int32.Parse(idUserAuth));

        if (user?.id != null)
        {
            var userFun = await _repositoryManager.UsuarioFuncionarioRepository.GetByUserId(user.id!.Value);
            user.UsuarioFuncionarios = userFun;
        }

        return Ok(user?.ToResponseDto());
    }

    [HttpPut("profile"), Authorize]
    public async Task<ActionResult<TransactionEN>> UpdateProfile([FromBody] UserProfile perfil)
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

    [HttpDelete("{id:int}"), Authorize]
    [HasPermission("Form.Usuario.Delete")]
    public async Task<ActionResult<TransactionEN>> Delete(int id)
    {

        var idUserAuth = User.FindFirst("id")?.Value;

        if (string.IsNullOrEmpty(idUserAuth))
        {
            _logger.LogWarning("No se pudo obtener el ID del usuario autenticado");
            return Unauthorized(new { error = "Usuario no autenticado" });
        }

        var usuarioExist = await _repositoryManager.UsuarioRepository.GetById(id);

        if (usuarioExist == null)
        {
            _logger.LogInformation("al intentar actualizar el usuario con el id:{id} no se encontró en la base de datos", id);
            return NotFound();
        }

        var result = await _repositoryManager.UsuarioRepository.DeleteUser(id);

        if (!result.Success)
        {
            _logger.LogWarning("Ocurrio un error al eliminar el usuario con id: {id}", id);
            return BadRequest(new { error = result.Message });
        }

        return Ok(result);

    }

}