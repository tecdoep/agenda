using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

public interface IJwtService
{
    string GenerateToken(Usuario user, Rol? rol);
    int? ValidateToken(string token);
}