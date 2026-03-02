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

public class EstatusControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IRepository<Estatus>> _mockEstatusRepository;
    private readonly Mock<ILogger<EstadoController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly EstatusController _controller;
    private const string TestUserId = "user123";

    public EstatusControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockEstatusRepository = new Mock<IRepository<Estatus>>();
        _mockLogger = new Mock<ILogger<EstadoController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.EstatusRepository).Returns(_mockEstatusRepository.Object);

        _controller = new EstatusController(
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
    public async Task Index_DebeRetornarOkConListaDeEstatus()
    {
        // Arrange
        var estatusList = new List<Estatus>
        {
            new() { Id = 1, Nombre = "Pendiente" },
            new() { Id = 2, Nombre = "Completado" }
        };

        _mockEstatusRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(estatusList);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedEstatus = Assert.IsAssignableFrom<List<Estatus>>(okResult.Value);
        Assert.Equal(2, returnedEstatus.Count);
    }

    [Fact]
    public async Task Index_ConListaVacia_DebeRetornarOkConListaVacia()
    {
        // Arrange
        var estatusList = new List<Estatus>();

        _mockEstatusRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(estatusList);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedEstatus = Assert.IsAssignableFrom<List<Estatus>>(okResult.Value);
        Assert.Empty(returnedEstatus);
    }

    [Fact]
    public async Task Index_DebeLlamarGetAllDelRepositorio()
    {
        // Arrange
        var estatusList = new List<Estatus>();
        _mockEstatusRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(estatusList);

        // Act
        await _controller.Index();

        // Assert
        _mockEstatusRepository.Verify(repo => repo.GetAll(), Times.Once);
    }

    #endregion
}
