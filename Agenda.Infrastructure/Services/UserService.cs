using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;
using Agenda.Core.Extensions;

namespace Agenda.Infrastructure.Services;

public interface IUserService
{
    Task<TransactionEN> Register(UsuarioCreateDto dto);
}

public class UserService(
    IDbRepositoryManager repositoryManager,
    ILogger<SeguimientoService> logger) : IUserService
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<SeguimientoService> _logger = logger;
    public async Task<TransactionEN> Register(UsuarioCreateDto dto)
    {
        if (await _repositoryManager.UsuarioRepository.ExisteLogin(dto.Login))
        {
            _logger.LogWarning("Intento de registro con login duplicado: {Login}", dto.Login);
            return new TransactionEN
            {
                Success = false,
                Message = $"La clave de usuario '{dto.Login}' ya está en uso"
            };
        }

        var usuario = dto.ToModel();

        var result = await _repositoryManager.UsuarioRepository.InsertUser(usuario);

        if (!result.Success)
        {
            _logger.LogWarning("Error al registrar usuario: {Message}", result.Message);
            return new TransactionEN
            {
                Success = false,
                Message = result.Message
            };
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

        return new TransactionEN
        {
            Success = true,
            Message = "Usuario registrado exitosamente",
            Id = result.Id
        };
    }
}
