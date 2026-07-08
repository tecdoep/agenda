using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

public interface IRefreshTokenStore
{
    Task<string> CreateToken(int userId);
    Task<RefreshToken?> GetToken(string token);
    Task RevokeToken(string token);
    Task RevokeAllUserTokens(int userId);
}
