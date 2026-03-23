using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Extensions;
using Agenda.Core.Models;

namespace Agenda.Core.Extensions;

/// <summary>
/// Métodos de extensión para transformar Usuario → DTOs
/// </summary>
public static class UsuarioExtensions
{
    /// <summary>
    /// Transforma un Usuario a UsuarioResponseDto
    /// </summary>
    public static UsuarioResponseDto ToResponseDto(this Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(usuario.id);

        return new UsuarioResponseDto
        {
            Id = usuario.id.Value,
            NombreUsuario = usuario.NombreUsuario,
            Login = usuario.Login,
            Email = usuario.email,
            Rol = usuario.rol,
            Activo = usuario.Activo,
            FechaAlta = usuario.FechaAlta,
            Funcionarios = [.. usuario.UsuarioFuncionarios.Select(uf => uf.Funcionario.ToSimpleDto())]
        };
    }

    /// <summary>
    /// Transforma una colección de Usuarios a DTOs
    /// </summary>
    public static List<UsuarioResponseDto> ToResponseDtoList(this IEnumerable<Usuario> usuarios)
    {
        return [.. usuarios.Select(u => u.ToResponseDto())];
    }

    /// <summary>
    /// Transforma UsuarioCreateDto → Usuario (sin ID)
    /// </summary>
    public static Usuario ToModel(this UsuarioCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Usuario
        {
            NombreUsuario = dto.NombreUsuario,
            Login = dto.Login,
            Contraseña = dto.Contraseña,
            email = dto.email,
            rol = dto.rol,
            Activo = dto.Activo
        };
    }

    /// <summary>
    /// Transforma UsuarioUpdateDto → Usuario (con ID)
    /// </summary>
    public static Usuario ToModel(this UsuarioUpdateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Usuario
        {
            id = dto.Id,
            NombreUsuario = dto.NombreUsuario,
            Login = dto.Login,
            Contraseña = dto.Contraseña,
            email = dto.email,
            rol = dto.rol,
            Activo = dto.Activo
        };
    }
}