using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Agenda.Infrastructure.Services;

public class JwtService(IConfiguration configuration) : IJwtService
{
    readonly IConfiguration _config = configuration;
    public string GenerateToken(Usuario user)
    {
        var claims = new[]
        {
            new Claim("id",user.id.ToString()!),
            new Claim("user", user.NombreUsuario),
            new Claim("rol", user.rol??""),
            new Claim("auth", "true"),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"] ?? ""));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["JWT:Issuer"],
            audience: _config["JWT:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(_config["JWT:ExpireMinutes"])),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
