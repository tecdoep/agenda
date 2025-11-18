using Agenda.Models;

namespace Agenda.Interfaces.Service;

public interface IJwtService
{
    string GenerateToken(Usuario user);
}