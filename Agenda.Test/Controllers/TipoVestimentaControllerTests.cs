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

public class TipoVestimentaControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IRepository<TipoVestimenta>> _mockTipoVestimentaRepository;
    private readonly Mock<ILogger<TipoVestimentaController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly TipoVestimentaController _controller;
    private const string TestUserId = "user123";

    public TipoVestimentaControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockTipoVestimentaRepository = new Mock<IRepository<TipoVestimenta>>();
        _mockLogger = new Mock<ILogger<TipoVestimentaController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.TipoVestimentaRepository).Returns(_mockTipoVestimentaRepository.Object);

        _controller = new TipoVestimentaController(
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
    public async Task Index_DebeRetornarOkConListaDeTiposVestimenta()
    {
        // Arrange
        var tiposVestimenta = new List<TipoVestimenta>
        {
            new() { id_vestimenta = 1, tipo_vestimenta = "Formal" },
            new() { id_vestimenta = 2, tipo_vestimenta = "Casual" }
        };

        _mockTipoVestimentaRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(tiposVestimenta);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedTipos = Assert.IsAssignableFrom<List<TipoVestimenta>>(okResult.Value);
        Assert.Equal(2, returnedTipos.Count);
    }

    [Fact]
    public async Task Index_ConListaVacia_DebeRetornarOkConListaVacia()
    {
        // Arrange
        var tiposVestimenta = new List<TipoVestimenta>();

        _mockTipoVestimentaRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(tiposVestimenta);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedTipos = Assert.IsAssignableFrom<List<TipoVestimenta>>(okResult.Value);
        Assert.Empty(returnedTipos);
    }

    [Fact]
    public async Task Index_DebeLlamarGetAllDelRepositorio()
    {
        // Arrange
        var tiposVestimenta = new List<TipoVestimenta>();
        _mockTipoVestimentaRepository
            .Setup(repo => repo.GetAll())
            .ReturnsAsync(tiposVestimenta);

        // Act
        await _controller.Index();

        // Assert
        _mockTipoVestimentaRepository.Verify(repo => repo.GetAll(), Times.Once);
    }

    #endregion
}
