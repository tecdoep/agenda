using Agenda.Controllers;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace Agenda.Test.Controllers;

public class EstadoControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IRepository<Estado>> _mockEstadoRepository;
    private readonly Mock<ILogger<EstadoController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly EstadoController _controller;
    private const string TestUserId = "user123";

    public EstadoControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockEstadoRepository = new Mock<IRepository<Estado>>();
        _mockLogger = new Mock<ILogger<EstadoController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.EstadoRepository).Returns(_mockEstadoRepository.Object);

        _controller = new EstadoController(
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
    public async Task Index_DebeRetornarOkConListaDeEstados()
    {
        // Arrange
        var estados = new List<Estado>
        {
            new() { idEstado = 1, estado = "Aguascalientes" },
            new() { idEstado = 2, estado = "Baja California" }
        };

        _mockEstadoRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(estados);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedEstados = Assert.IsAssignableFrom<List<Estado>>(okResult.Value);
        Assert.Equal(2, returnedEstados.Count);
    }

    [Fact]
    public async Task Index_ConListaVacia_DebeRetornarOkConListaVacia()
    {
        // Arrange
        var estados = new List<Estado>();

        _mockEstadoRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(estados);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedEstados = Assert.IsAssignableFrom<List<Estado>>(okResult.Value);
        Assert.Empty(returnedEstados);
    }

    [Fact]
    public async Task Index_DebeLlamarGetAllDelRepositorio()
    {
        // Arrange
        var estados = new List<Estado>();
        _mockEstadoRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(estados);

        // Act
        await _controller.Index();

        // Assert
        _mockEstadoRepository.Verify(repo => repo.GetAll(), Times.Once);
    }

    #endregion
}
