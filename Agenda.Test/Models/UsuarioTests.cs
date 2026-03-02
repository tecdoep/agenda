using Agenda.Models;
using Xunit;

namespace Agenda.Test
{
    public class UsuarioTests
    {
        [Fact]
        public void Usuario_Properties_ShouldBeAssignedAndRetrievedCorrectly()
        {
            // Arrange
            var user = new Usuario();

            // Act
            user.id = 10;
            user.NombreUsuario = "John Doe";
            user.Login = "johndoe";
            user.Contraseña = "securepassword";
            user.Activo = true;
            var now = DateTime.Now;
            user.FechaAlta = now;

            // Assert
            Assert.Equal(10, user.id);
            Assert.Equal("John Doe", user.NombreUsuario);
            Assert.Equal("johndoe", user.Login);
            Assert.Equal("securepassword", user.Contraseña);
            Assert.True(user.Activo);
            Assert.Equal(now, user.FechaAlta);
        }

        [Fact]
        public void Usuario_NombreUsuario_CanBeNullOrEmpty()
        {
            var user = new Usuario();

            user.NombreUsuario = null;
            Assert.Null(user.NombreUsuario);

            user.NombreUsuario = "";
            Assert.Equal("", user.NombreUsuario);
        }

        [Fact]
        public void Usuario_Activo_DefaultValue_ShouldBeFalse()
        {
            var user = new Usuario();
            Assert.False(user.Activo);
        }
    }
}
