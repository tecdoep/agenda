using Agenda.Controllers;
using Agenda.Core.Dtos;
using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Infrastructure.Dtos.Usuario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace Agenda.Test.Controllers;

public class UserControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
    private readonly Mock<IUsuarioFuncionarioRepository> _mockUsuarioFuncionarioRepository;
    private readonly Mock<IJwtService> _mockJwtService;
    private readonly Mock<ILogger<UserController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly UserController _controller;
    private const string TestUserId = "123";
    private const string TestToken = "test.jwt.token";

    public UserControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockUsuarioRepository = new Mock<IUsuarioRepository>();
        _mockUsuarioFuncionarioRepository = new Mock<IUsuarioFuncionarioRepository>();
        _mockJwtService = new Mock<IJwtService>();
        _mockLogger = new Mock<ILogger<UserController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.UsuarioRepository).Returns(_mockUsuarioRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.UsuarioFuncionarioRepository).Returns(_mockUsuarioFuncionarioRepository.Object);

        _controller = new UserController(
            _mockRepositoryManager.Object,
            _mockJwtService.Object,
            _mockLogger.Object,
            _mockCacheStore.Object
        );

        var claims = new List<Claim> { new Claim("id", TestUserId) };
        var identity = new ClaimsIdentity(claims, "Test");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    #region Login Tests

    [Fact]
    public async Task Login_ConCredencialesValidas_DebeRetornarOkConToken()
    {
        // Arrange
        var loginDto = new Login { Usuario = "admin", Password = "password123" };
        var usuario = new Usuario
        {
            id = 1,
            Login = "admin",
            Contraseña = "hashedPassword",
            NombreUsuario = "Administrador"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.GetByUserName(loginDto.Usuario))
            .ReturnsAsync(usuario);

        _mockUsuarioRepository
            .Setup(repo => repo.ValidLoginPassword(loginDto.Password, usuario.Contraseña!))
            .Returns(true);

        _mockJwtService
            .Setup(jwt => jwt.GenerateToken(usuario))
            .Returns(TestToken);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        dynamic? value = okResult.Value;
        Assert.NotNull(value);
        Assert.Equal(TestToken, value.GetType().GetProperty("Token")?.GetValue(value, null));
        Assert.Equal(1, value.GetType().GetProperty("id")?.GetValue(value, null));
    }

    [Fact]
    public async Task Login_ConUsuarioInexistente_DebeRetornarUnauthorized()
    {
        // Arrange
        var loginDto = new Login { Usuario = "noexiste", Password = "password123" };

        _mockUsuarioRepository
            .Setup(repo => repo.GetByUserName(loginDto.Usuario))
            .ReturnsAsync((Usuario?)null);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
    }

    [Fact]
    public async Task Login_ConPasswordIncorrecta_DebeRetornarUnauthorized()
    {
        // Arrange
        var loginDto = new Login { Usuario = "admin", Password = "wrongpassword" };
        var usuario = new Usuario
        {
            id = 1,
            Login = "admin",
            Contraseña = "hashedPassword"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.GetByUserName(loginDto.Usuario))
            .ReturnsAsync(usuario);

        _mockUsuarioRepository
            .Setup(repo => repo.ValidLoginPassword(loginDto.Password, usuario.Contraseña!))
            .Returns(false);

        // Act
        var result = await _controller.Login(loginDto);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
        _mockJwtService.Verify(jwt => jwt.GenerateToken(It.IsAny<Usuario>()), Times.Never);
    }

    #endregion

    #region Register Tests

    [Fact]
    public async Task Register_ConDatosValidos_DebeRetornarOk()
    {
        // Arrange
        var dto = new UsuarioCreateDto
        {
            Login = "newuser",
            NombreUsuario = "Nuevo Usuario",
            Contraseña = "password123",
            email = "newuser@test.com",
            rol = "User",
            Activo = true,
            FuncionariosIds = new List<int> { 1, 2 }
        };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Id = 10,
            Message = "Usuario creado correctamente"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.ExisteLogin(dto.Login, It.IsAny<int?>()))
            .ReturnsAsync(false);

        _mockUsuarioRepository
            .Setup(repo => repo.InsertUser(It.IsAny<Usuario>()))
            .ReturnsAsync(transactionResult);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.SetFuncionarios(transactionResult.Id, dto.FuncionariosIds))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Register(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN>(okResult.Value);
        Assert.True(resultData.Success);
        Assert.Equal(10, resultData.Id);

        _mockUsuarioFuncionarioRepository.Verify(
            repo => repo.SetFuncionarios(10, dto.FuncionariosIds),
            Times.Once
        );
    }

    [Fact]
    public async Task Register_ConLoginDuplicado_DebeRetornarBadRequest()
    {
        // Arrange
        var dto = new UsuarioCreateDto
        {
            Login = "existinguser",
            NombreUsuario = "Usuario",
            Contraseña = "password",
            email = "user@test.com",
            rol = "User",
            Activo = true,
            FuncionariosIds = new List<int>()
        };

        _mockUsuarioRepository
            .Setup(repo => repo.ExisteLogin(dto.Login, It.IsAny<int?>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Register(dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);

        _mockUsuarioRepository.Verify(
            repo => repo.InsertUser(It.IsAny<Usuario>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Register_ConModeloInvalido_DebeRetornarBadRequest()
    {
        // Arrange
        var dto = new UsuarioCreateDto();
        _controller.ModelState.AddModelError("Login", "El login es requerido");

        // Act
        var result = await _controller.Register(dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_ConDatosValidos_DebeRetornarOk()
    {
        // Arrange
        var userId = 5;
        var dto = new UsuarioUpdateDto
        {
            Id = userId,
            Login = "updateduser",
            NombreUsuario = "Usuario Actualizado",
            email = "updated@test.com",
            rol = "Admin",
            Activo = true,
            FuncionariosIds = new List<int> { 1, 2 }
        };

        var usuarioExistente = new Usuario
        {
            id = userId,
            Login = "oldlogin",
            NombreUsuario = "Usuario Viejo"
        };

        var funcionariosActuales = new List<UsuarioFuncionario>
        {
            new() { FuncionarioId = 3 },
            new() { FuncionarioId = 4 }
        };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Message = "Usuario actualizado"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync(usuarioExistente);

        _mockUsuarioRepository
            .Setup(repo => repo.ExisteLogin(dto.Login, userId))
            .ReturnsAsync(false);

        _mockUsuarioRepository
            .Setup(repo => repo.UpdateUser(It.IsAny<Usuario>(), usuarioExistente))
            .ReturnsAsync(transactionResult);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.GetByUserId(userId))
            .ReturnsAsync(funcionariosActuales);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.DeleteFuncionariosByUser(userId))
            .Returns(Task.CompletedTask);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.SetFuncionarios(userId, dto.FuncionariosIds))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Update(userId, dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN>(okResult.Value);
        Assert.True(resultData.Success);

        _mockUsuarioFuncionarioRepository.Verify(
            repo => repo.DeleteFuncionariosByUser(userId),
            Times.Once
        );

        _mockUsuarioFuncionarioRepository.Verify(
            repo => repo.SetFuncionarios(userId, dto.FuncionariosIds),
            Times.Once
        );
    }

    [Fact]
    public async Task Update_ConUsuarioInexistente_DebeRetornarNotFound()
    {
        // Arrange
        var userId = 999;
        var dto = new UsuarioUpdateDto
        {
            Id = userId,
            Login = "user",
            NombreUsuario = "Usuario",
            email = "user@test.com",
            rol = "User",
            Activo = true,
            FuncionariosIds = new List<int>()
        };

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync((Usuario?)null);

        // Act
        var result = await _controller.Update(userId, dto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);
    }

    [Fact]
    public async Task Update_ConLoginDuplicado_DebeRetornarBadRequest()
    {
        // Arrange
        var userId = 5;
        var dto = new UsuarioUpdateDto
        {
            Id = userId,
            Login = "duplicatelogin",
            NombreUsuario = "Usuario",
            email = "user@test.com",
            rol = "User",
            Activo = true,
            FuncionariosIds = new List<int>()
        };

        var usuarioExistente = new Usuario { id = userId };

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync(usuarioExistente);

        _mockUsuarioRepository
            .Setup(repo => repo.ExisteLogin(dto.Login, userId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(userId, dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    #endregion

    #region GetAllUsers Tests

    [Fact]
    public async Task GetAllUsers_DebeRetornarListaDeUsuarios()
    {
        // Arrange
        var usuarios = new List<Usuario>
        {
            new() { id = 1, Login = "user1", NombreUsuario = "Usuario 1", email = "user1@test.com", rol = "Admin", Activo = true },
            new() { id = 2, Login = "user2", NombreUsuario = "Usuario 2", email = "user2@test.com", rol = "User", Activo = true }
        };

        var funcionarios1 = new List<UsuarioFuncionario> { new() { FuncionarioId = 1 } };
        var funcionarios2 = new List<UsuarioFuncionario> { new() { FuncionarioId = 2 } };

        _mockUsuarioRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(usuarios);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.GetByUserId(1))
            .ReturnsAsync(funcionarios1);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.GetByUserId(2))
            .ReturnsAsync(funcionarios2);

        // Act
        var result = await _controller.GetAllUsers();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUsers = Assert.IsAssignableFrom<IEnumerable<UsuarioResponseDto>>(okResult.Value);
        Assert.Equal(2, returnedUsers.Count());
    }

    #endregion

    #region GetLoggedUser Tests

    [Fact]
    public async Task GetLoggedUser_ConUsuarioAutenticado_DebeRetornarUsuario()
    {
        // Arrange
        var userId = int.Parse(TestUserId);
        var usuario = new Usuario
        {
            id = userId,
            Login = "testuser",
            NombreUsuario = "Test User",
            email = "test@test.com",
            rol = "Admin",
            Activo = true
        };

        var funcionarios = new List<UsuarioFuncionario> { new() { FuncionarioId = 1 } };

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync(usuario);

        _mockUsuarioFuncionarioRepository
            .Setup(repo => repo.GetByUserId(userId))
            .ReturnsAsync(funcionarios);

        // Act
        var result = await _controller.GetLoggedUser();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedUser = Assert.IsType<UsuarioResponseDto>(okResult.Value);
        Assert.Equal(userId, returnedUser.Id);
        Assert.Equal("testuser", returnedUser.Login);
    }

    #endregion

    #region UpdateProfile Tests

    [Fact]
    public async Task UpdateProfile_ConDatosValidos_DebeRetornarOk()
    {
        // Arrange
        var perfil = new UserProfile
        {
            NombreUsuario = "Nombre Actualizado",
            email = "nuevo@test.com"
        };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Message = "Perfil actualizado"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.UpdateProfile(int.Parse(TestUserId), perfil))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.UpdateProfile(perfil);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN>(okResult.Value);
        Assert.True(resultData.Success);

        _mockUsuarioRepository.Verify(
            repo => repo.UpdateProfile(int.Parse(TestUserId), perfil),
            Times.Once
        );
    }

    [Fact]
    public async Task UpdateProfile_SinUsuarioAutenticado_DebeRetornarUnauthorized()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal();
        var perfil = new UserProfile
        {
            NombreUsuario = "Nombre",
            email = "email@test.com"
        };

        // Act
        var result = await _controller.UpdateProfile(perfil);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
    }

    [Fact]
    public async Task UpdateProfile_ConModeloInvalido_DebeRetornarBadRequest()
    {
        // Arrange
        var perfil = new UserProfile
        {
            NombreUsuario = "Nombre",
            email = "email@test.com"
        };
        _controller.ModelState.AddModelError("email", "El email es requerido");

        // Act
        var result = await _controller.UpdateProfile(perfil);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_ConIdValido_DebeRetornarOk()
    {
        // Arrange
        var userId = 5;
        var usuario = new Usuario { id = userId, Login = "userToDelete" };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Message = "Usuario eliminado"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync(usuario);

        _mockUsuarioRepository
            .Setup(repo => repo.DeleteUser(userId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Delete(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN>(okResult.Value);
        Assert.True(resultData.Success);

        _mockUsuarioRepository.Verify(repo => repo.DeleteUser(userId), Times.Once);
    }

    [Fact]
    public async Task Delete_ConUsuarioInexistente_DebeRetornarNotFound()
    {
        // Arrange
        var userId = 999;

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync((Usuario?)null);

        // Act
        var result = await _controller.Delete(userId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        _mockUsuarioRepository.Verify(
            repo => repo.DeleteUser(It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Delete_SinUsuarioAutenticado_DebeRetornarUnauthorized()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal();
        var userId = 5;

        // Act
        var result = await _controller.Delete(userId);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);
    }

    [Fact]
    public async Task Delete_CuandoFalla_DebeRetornarBadRequest()
    {
        // Arrange
        var userId = 5;
        var usuario = new Usuario { id = userId };

        var transactionResult = new TransactionEN
        {
            Success = false,
            Message = "No se pudo eliminar el usuario"
        };

        _mockUsuarioRepository
            .Setup(repo => repo.GetById(userId))
            .ReturnsAsync(usuario);

        _mockUsuarioRepository
            .Setup(repo => repo.DeleteUser(userId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Delete(userId);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    #endregion
}
