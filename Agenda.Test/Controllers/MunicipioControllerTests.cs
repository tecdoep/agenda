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

public class MunicipioControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IRepository<Municipio>> _mockMunicipioRepository;
    private readonly Mock<ILogger<MunicipioController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly MunicipioController _controller;
    private const string TestUserId = "user123";

    public MunicipioControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockMunicipioRepository = new Mock<IRepository<Municipio>>();
        _mockLogger = new Mock<ILogger<MunicipioController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.MunicipioRepository).Returns(_mockMunicipioRepository.Object);

        _controller = new MunicipioController(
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

    #region FilterByIdEstado Tests

    [Fact]
    public async Task FilterByIdEstado_ConIdValido_DebeRetornarOkConMunicipios()
    {
        // Arrange
        var idEstado = 1;
        var municipios = new List<Municipio>
        {
            new() { idMpio = 1, municipio = "Aguascalientes", idEstado = idEstado },
            new() { idMpio = 2, municipio = "Calvillo", idEstado = idEstado }
        };

        _mockMunicipioRepository
            .Setup(repo => repo.FilterById(idEstado))
            .ReturnsAsync(municipios);

        // Act
        var result = await _controller.FilterByIdEstado(idEstado);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMunicipios = Assert.IsAssignableFrom<List<Municipio>>(okResult.Value);
        Assert.Equal(2, returnedMunicipios.Count);
        Assert.All(returnedMunicipios, m => Assert.Equal(idEstado, m.idEstado));
    }

    [Fact]
    public async Task FilterByIdEstado_SinMunicipios_DebeRetornarOkConListaVacia()
    {
        // Arrange
        var idEstado = 999;
        var municipios = new List<Municipio>();

        _mockMunicipioRepository
            .Setup(repo => repo.FilterById(idEstado))
            .ReturnsAsync(municipios);

        // Act
        var result = await _controller.FilterByIdEstado(idEstado);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMunicipios = Assert.IsAssignableFrom<List<Municipio>>(okResult.Value);
        Assert.Empty(returnedMunicipios);
    }

    [Fact]
    public async Task FilterByIdEstado_DebeLlamarFilterByIdDelRepositorio()
    {
        // Arrange
        var idEstado = 5;
        var municipios = new List<Municipio>();
        _mockMunicipioRepository
            .Setup(repo => repo.FilterById(idEstado))
            .ReturnsAsync(municipios);

        // Act
        await _controller.FilterByIdEstado(idEstado);

        // Assert
        _mockMunicipioRepository.Verify(repo => repo.FilterById(idEstado), Times.Once);
    }

    [Fact]
    public async Task FilterByIdEstado_ConIdCero_DebeRetornarOk()
    {
        // Arrange
        var idEstado = 0;
        var municipios = new List<Municipio>();

        _mockMunicipioRepository
            .Setup(repo => repo.FilterById(idEstado))
            .ReturnsAsync(municipios);

        // Act
        var result = await _controller.FilterByIdEstado(idEstado);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult);
    }

    #endregion
}
