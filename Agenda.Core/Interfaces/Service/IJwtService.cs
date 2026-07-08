using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

public interface IJwtService
{
    string GenerateToken(Usuario user);
    int? ValidateToken(string token);
}