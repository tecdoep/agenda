using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace Agenda.Infrastructure.Services;

public class RefreshTokenStore(ILogger<RefreshTokenStore> logger) : IRefreshTokenStore
{
    private readonly ConcurrentDictionary<string, RefreshToken> _tokens = new();
    private readonly ILogger<RefreshTokenStore> _logger = logger;

    private static readonly TimeSpan TokenLifetime = TimeSpan.FromDays(7);

    public Task<string> CreateToken(int userId)
    {
        var tokenBytes = new byte[64];
        RandomNumberGenerator.Fill(tokenBytes);
        var tokenString = Convert.ToBase64String(tokenBytes);

        var refreshToken = new RefreshToken
        {
            Token = tokenString,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.Add(TokenLifetime),
            Revoked = false
        };

        _tokens[tokenString] = refreshToken;
        _logger.LogDebug("Refresh token creado para usuario {UserId}", userId);

        return Task.FromResult(tokenString);
    }

    public Task<RefreshToken?> GetToken(string token)
    {
        if (_tokens.TryGetValue(token, out var refreshToken))
        {
            return Task.FromResult<RefreshToken?>(refreshToken);
        }
        return Task.FromResult<RefreshToken?>(null);
    }

    public Task RevokeToken(string token)
    {
        if (_tokens.TryGetValue(token, out var refreshToken))
        {
            refreshToken.Revoked = true;
            _logger.LogDebug("Refresh token revocado para usuario {UserId}", refreshToken.UserId);
        }
        return Task.CompletedTask;
    }

    public Task RevokeAllUserTokens(int userId)
    {
        var userTokens = _tokens.Values
            .Where(t => t.UserId == userId && t.IsActive)
            .ToList();

        foreach (var token in userTokens)
        {
            token.Revoked = true;
        }

        _logger.LogDebug("Todos los refresh tokens revocados para usuario {UserId} (total: {Count})", userId, userTokens.Count);
        return Task.CompletedTask;
    }

    public void CleanupExpired()
    {
        var expired = _tokens.Values
            .Where(t => t.IsExpired)
            .ToList();

        foreach (var token in expired)
        {
            _tokens.TryRemove(token.Token, out _);
        }

        if (expired.Count > 0)
        {
            _logger.LogInformation("Limpieza de refresh tokens expirados: {Count} removidos", expired.Count);
        }
    }
}
