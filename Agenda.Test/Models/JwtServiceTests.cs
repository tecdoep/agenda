using Agenda.Models;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Agenda.Services;

namespace Agenda.Test
{
    public class JwtServiceTests
    {
        private JwtService CreateJwtService()
        {
            // Mock configuration values for JWT
            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["JWT:Key"]).Returns("a-string-secret-at-least-256-bits-long");
            configMock.Setup(c => c["JWT:Issuer"]).Returns("TestIssuer");
            configMock.Setup(c => c["JWT:Audience"]).Returns("TestAudience");
            configMock.Setup(c => c["JWT:ExpireMinutes"]).Returns("60");

            return new JwtService(configMock.Object);
        }

        [Fact]
        public void GenerateToken_ShouldReturn_ValidJwtString()
        {
            // Arrange
            var jwtService = CreateJwtService();
            var user = new Usuario
            {
                id = 1,
                NombreUsuario = "TestUser",
                Login = "testlogin",
                Contraseña = "password",
                Activo = true,
                FechaAlta = System.DateTime.Now
            };

            // Act
            var token = jwtService.GenerateToken(user);

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(token));
        }

        [Fact]
        public void GenerateToken_ShouldContainExpectedClaims()
        {
            // Arrange
            var jwtService = CreateJwtService();
            var user = new Usuario
            {
                id = 2,
                NombreUsuario = "Alice",
                Login = "alice",
                Contraseña = "password",
                Activo = true,
                FechaAlta = System.DateTime.Now
            };

            // Act
            var token = jwtService.GenerateToken(user);

            // Decode token
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // Assert
            Assert.Contains(jwtToken.Claims, c => c.Type == "id" && c.Value == "2");
            Assert.Contains(jwtToken.Claims, c => c.Type == "user" && c.Value == "Alice");
            Assert.Contains(jwtToken.Claims, c => c.Type == "auth" && c.Value == "true");
            Assert.Equal("TestIssuer", jwtToken.Issuer);
            Assert.Equal("TestAudience", jwtToken.Audiences.First());
        }
    }
}
