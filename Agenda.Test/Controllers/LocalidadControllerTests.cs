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

public class LocalidadControllerTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IRepository<Localidad>> _mockLocalidadRepository;
    private readonly Mock<ILogger<LocalidadController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockCacheStore;
    private readonly LocalidadController _controller;
    private const string TestUserId = "user123";

    public LocalidadControllerTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockLocalidadRepository = new Mock<IRepository<Localidad>>();
        _mockLogger = new Mock<ILogger<LocalidadController>>();
        _mockCacheStore = new Mock<IOutputCacheStore>();

        _mockRepositoryManager.Setup(rm => rm.LocalidadRepository).Returns(_mockLocalidadRepository.Object);

        _controller = new LocalidadController(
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

    #region FilterByIdMunicipio Tests

    [Fact]
    public async Task FilterByIdMunicipio_ConIdValido_DebeRetornarOkConLocalidades()
    {
        // Arrange
        var idMunicipio = 1;
        var localidades = new List<Localidad>
        {
            new() { IdLocalidad = 1, NomLoc = "Centro", IdMunicipio = idMunicipio },
            new() { IdLocalidad = 2, NomLoc = "Norte", IdMunicipio = idMunicipio }
        };

        _mockLocalidadRepository
            .Setup(repo => repo.FilterById(idMunicipio))
            .ReturnsAsync(localidades);

        // Act
        var result = await _controller.FilterByIdMunicipio(idMunicipio);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedLocalidades = Assert.IsAssignableFrom<List<Localidad>>(okResult.Value);
        Assert.Equal(2, returnedLocalidades.Count);
        Assert.All(returnedLocalidades, l => Assert.Equal(idMunicipio, l.IdMunicipio));
    }

    [Fact]
    public async Task FilterByIdMunicipio_SinLocalidades_DebeRetornarOkConListaVacia()
    {
        // Arrange
        var idMunicipio = 999;
        var localidades = new List<Localidad>();

        _mockLocalidadRepository
            .Setup(repo => repo.FilterById(idMunicipio))
            .ReturnsAsync(localidades);

        // Act
        var result = await _controller.FilterByIdMunicipio(idMunicipio);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedLocalidades = Assert.IsAssignableFrom<List<Localidad>>(okResult.Value);
        Assert.Empty(returnedLocalidades);
    }

    [Fact]
    public async Task FilterByIdMunicipio_DebeLlamarFilterByIdDelRepositorio()
    {
        // Arrange
        var idMunicipio = 5;
        var localidades = new List<Localidad>();
        _mockLocalidadRepository
            .Setup(repo => repo.FilterById(idMunicipio))
            .ReturnsAsync(localidades);

        // Act
        await _controller.FilterByIdMunicipio(idMunicipio);

        // Assert
        _mockLocalidadRepository.Verify(repo => repo.FilterById(idMunicipio), Times.Once);
    }

    [Fact]
    public async Task FilterByIdMunicipio_ConIdCero_DebeRetornarOk()
    {
        // Arrange
        var idMunicipio = 0;
        var localidades = new List<Localidad>();

        _mockLocalidadRepository
            .Setup(repo => repo.FilterById(idMunicipio))
            .ReturnsAsync(localidades);

        // Act
        var result = await _controller.FilterByIdMunicipio(idMunicipio);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult);
    }

    #endregion
}
