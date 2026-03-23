using Agenda.Controllers;
using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace Agenda.Test.Controllers;

public class FuncionariosControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IFuncionariosRepository> _mockFuncionarioRepository;
    private readonly Mock<ILogger<FuncionariosController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly FuncionariosController _controller;
    private const string TestUserId = "user123";

    public FuncionariosControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockFuncionarioRepository = new Mock<IFuncionariosRepository>();
        _mockLogger = new Mock<ILogger<FuncionariosController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.FuncionarioRepository).Returns(_mockFuncionarioRepository.Object);

        _controller = new FuncionariosController(
            _mockRepositoryManager.Object,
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

    #region Index Tests

    [Fact]
    public async Task Index_DebeRetornarOkConListaDeFuncionarios()
    {
        // Arrange
        var funcionarios = new List<Funcionario>
        {
            new() { IdFuncionario = 1, NombreFuncionario = "Juan Pérez", Cargo = "Director" },
            new() { IdFuncionario = 2, NombreFuncionario = "María García", Cargo = "Subdirectora" }
        };

        _mockFuncionarioRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(funcionarios);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedFuncionarios = Assert.IsAssignableFrom<List<FuncionarioSimpleDto>>(okResult.Value);
        Assert.Equal(2, returnedFuncionarios.Count);
        Assert.Equal("Juan Pérez", returnedFuncionarios[0].NombreFuncionario);
        Assert.Equal("Director", returnedFuncionarios[0].Cargo);
    }

    [Fact]
    public async Task Index_ConListaVacia_DebeRetornarOkConListaVacia()
    {
        // Arrange
        var funcionarios = new List<Funcionario>();

        _mockFuncionarioRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(funcionarios);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedFuncionarios = Assert.IsAssignableFrom<List<FuncionarioSimpleDto>>(okResult.Value);
        Assert.Empty(returnedFuncionarios);
    }

    [Fact]
    public async Task Index_DebeLlamarGetAllDelRepositorio()
    {
        // Arrange
        var funcionarios = new List<Funcionario>();
        _mockFuncionarioRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(funcionarios);

        // Act
        await _controller.Index();

        // Assert
        _mockFuncionarioRepository.Verify(repo => repo.GetAll(), Times.Once);
    }

    #endregion

    #region GetByUserAuth Tests

    [Fact]
    public async Task GetByUserAuth_DebeRetornarFuncionariosDelUsuario()
    {
        // Arrange
        var userId = int.Parse(TestUserId);
        var funcionarios = new List<Funcionario>
        {
            new() { IdFuncionario = 1, NombreFuncionario = "Juan Pérez", Cargo = "Director" }
        };

        _mockFuncionarioRepository
            .Setup(repo => repo.GetByUserId(userId))
            .ReturnsAsync(funcionarios);

        // Act
        var result = await _controller.GetByUserAuth();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedFuncionarios = Assert.IsAssignableFrom<List<FuncionarioSimpleDto>>(okResult.Value);
        Assert.Single(returnedFuncionarios);
        Assert.Equal("Juan Pérez", returnedFuncionarios[0].NombreFuncionario);

        _mockFuncionarioRepository.Verify(repo => repo.GetByUserId(userId), Times.Once);
    }

    [Fact]
    public async Task GetByUserAuth_ConUsuarioSinFuncionarios_DebeRetornarListaVacia()
    {
        // Arrange
        var userId = int.Parse(TestUserId);
        var funcionarios = new List<Funcionario>();

        _mockFuncionarioRepository
            .Setup(repo => repo.GetByUserId(userId))
            .ReturnsAsync(funcionarios);

        // Act
        var result = await _controller.GetByUserAuth();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedFuncionarios = Assert.IsAssignableFrom<List<FuncionarioSimpleDto>>(okResult.Value);
        Assert.Empty(returnedFuncionarios);
    }

    [Fact]
    public async Task GetByUserAuth_SinClaimDeId_DebeUsarUsuarioCero()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal();
        var funcionarios = new List<Funcionario>();

        _mockFuncionarioRepository
            .Setup(repo => repo.GetByUserId(0))
            .ReturnsAsync(funcionarios);

        // Act
        var result = await _controller.GetByUserAuth();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        _mockFuncionarioRepository.Verify(repo => repo.GetByUserId(0), Times.Once);
    }

    #endregion
}
