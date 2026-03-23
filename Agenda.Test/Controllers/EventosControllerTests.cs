using Agenda.Controllers;
using Agenda.Core.Dtos;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Infrastructure.Dtos.Evento;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Agenda.Test.Controllers;

public class EventosControllerTests
{
    private readonly Mock<ILogger<EventosController>> _mockLogger;
    private readonly Mock<IOutputCacheStore> _mockOutputCacheStore;
    private readonly Mock<IEventoService> _mockEventoService;
    private readonly EventosController _controller;
    private const string TestUserId = "user123";

    public EventosControllerTests()
    {
        _mockLogger = new Mock<ILogger<EventosController>>();
        _mockOutputCacheStore = new Mock<IOutputCacheStore>();
        _mockEventoService = new Mock<IEventoService>();

        _controller = new EventosController(
            _mockLogger.Object,
            _mockOutputCacheStore.Object,
            _mockEventoService.Object
        );

        // Setup User Claims
        var claims = new List<Claim>
        {
            new Claim("id", TestUserId),
            new Claim(ClaimTypes.Name, "Test User")
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    #region Index Tests

    [Fact]
    public async Task Index_ConUsuarioAutenticado_DebeRetornarOkConEventos()
    {
        // Arrange
        var expectedEventos = new List<EventoResponseDto>
        {
            new() { IdEvento = 1, NombreEvento = "Evento 1" },
            new() { IdEvento = 2, NombreEvento = "Evento 2" }
        };

        _mockEventoService
            .Setup(s => s.LoadAllEvents(TestUserId))
            .ReturnsAsync(expectedEventos);

        // Act
        var result = await _controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var eventos = Assert.IsAssignableFrom<IEnumerable<EventoResponseDto>>(okResult.Value);
        Assert.Equal(2, eventos.Count());
        Assert.Equal(200, okResult.StatusCode);

        _mockEventoService.Verify(s => s.LoadAllEvents(TestUserId), Times.Once);
    }

    [Fact]
    public async Task Index_SinUsuarioAutenticado_DebeRetornarUnauthorized()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal();

        // Act
        var result = await _controller.Index();

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result);
        Assert.Equal(401, unauthorizedResult.StatusCode);

        _mockEventoService.Verify(s => s.LoadAllEvents(It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region FilterByTwoDays Tests

    [Fact]
    public async Task FilterByTwoDays_ConUsuarioAutenticado_DebeRetornarEventosProximos()
    {
        // Arrange
        var expectedEventos = new List<EventoResponseDto>
        {
            new() { IdEvento = 1, NombreEvento = "Evento Hoy", Fecha = DateTime.Today },
            new() { IdEvento = 2, NombreEvento = "Evento Mañana", Fecha = DateTime.Today.AddDays(1) }
        };

        _mockEventoService
            .Setup(s => s.LoadTodayAndTwoDays(TestUserId))
            .ReturnsAsync(expectedEventos);

        // Act
        var result = await _controller.FilterByTwoDays();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var eventos = Assert.IsAssignableFrom<IEnumerable<EventoResponseDto>>(okResult.Value);
        Assert.Equal(2, eventos.Count());

        _mockEventoService.Verify(s => s.LoadTodayAndTwoDays(TestUserId), Times.Once);
    }

    [Fact]
    public async Task FilterByTwoDays_SinUsuarioAutenticado_DebeRetornarUnauthorized()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal();

        // Act
        var result = await _controller.FilterByTwoDays();

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
    }

    #endregion

    #region FuncionariosGestion Tests

    [Fact]
    public async Task FuncionariosGestion_DebeRetornarListaDeFuncionarios()
    {
        // Arrange
        var expectedFuncionarios = new List<FuncionarioGestion>
        {
            new() { IdFun = 1, Funcionario = "Juan Pérez", Cargo = "Director" },
            new() { IdFun = 2, Funcionario = "María García", Cargo = "Subdirectora" }
        };

        _mockEventoService
            .Setup(s => s.ObtenerFuncionariosGestion())
            .ReturnsAsync(expectedFuncionarios);

        // Act
        var result = await _controller.FuncionariosGestion();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var funcionarios = Assert.IsAssignableFrom<IEnumerable<FuncionarioGestion>>(okResult.Value);
        Assert.Equal(2, funcionarios.Count());
        Assert.Equal("Juan Pérez", funcionarios.First().Funcionario);

        _mockEventoService.Verify(s => s.ObtenerFuncionariosGestion(), Times.Once);
    }

    #endregion

    #region Details Tests

    [Fact]
    public async Task Details_ConIdValido_DebeRetornarOkConEvento()
    {
        // Arrange
        var expectedEvento = new EventoResponseDto
        {
            IdEvento = 1,
            NombreEvento = "Evento Test",
            Fecha = DateTime.Now
        };

        _mockEventoService
            .Setup(s => s.GetById(1, TestUserId))
            .ReturnsAsync(expectedEvento);

        // Act
        var result = await _controller.Details(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var evento = Assert.IsType<EventoResponseDto>(okResult.Value);
        Assert.Equal(1, evento.IdEvento);
        Assert.Equal("Evento Test", evento.NombreEvento);

        _mockEventoService.Verify(s => s.GetById(1, TestUserId), Times.Once);
    }

    [Fact]
    public async Task Details_ConIdInexistente_DebeRetornarNotFound()
    {
        // Arrange
        _mockEventoService
            .Setup(s => s.GetById(999, TestUserId))
            .ReturnsAsync((EventoResponseDto?)null);

        // Act
        var result = await _controller.Details(999);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        _mockEventoService.Verify(s => s.GetById(999, TestUserId), Times.Once);
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_ConDatosValidos_DebeRetornarOk()
    {
        // Arrange
        var dto = new EventoCreateDto
        {
            NombreEvento = "Nuevo Evento",
            Fecha = DateTime.Now.AddDays(1),
            Fin = DateTime.Now.AddDays(1).AddHours(2),
            Lugar = "Auditorio",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1
        };

        var transactionResult = new TransactionEN<EventoResponseDto>
        {
            Success = true,
            Id = 100,
            Message = "Evento creado correctamente",
            Data = new EventoResponseDto { IdEvento = 100, NombreEvento = "Nuevo Evento" }
        };

        _mockEventoService
            .Setup(s => s.Create(dto, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Create(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN<EventoResponseDto>>(okResult.Value);
        Assert.True(resultData.Success);
        Assert.Equal(100, resultData.Id);

        _mockEventoService.Verify(s => s.Create(dto, TestUserId), Times.Once);
    }

    [Fact]
    public async Task Create_ConModeloInvalido_DebeRetornarBadRequest()
    {
        // Arrange
        var dto = new EventoCreateDto();
        _controller.ModelState.AddModelError("NombreEvento", "El nombre es requerido");

        // Act
        var result = await _controller.Create(dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);

        _mockEventoService.Verify(s => s.Create(It.IsAny<EventoCreateDto>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Create_CuandoFalla_DebeRetornarBadRequest()
    {
        // Arrange
        var dto = new EventoCreateDto
        {
            NombreEvento = "Evento con Error",
            Fecha = DateTime.Now,
            Fin = DateTime.Now.AddHours(2),
            Lugar = "Lugar",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1
        };

        var transactionResult = new TransactionEN<EventoResponseDto>
        {
            Success = false,
            Message = "Error al crear el evento"
        };

        _mockEventoService
            .Setup(s => s.Create(dto, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Create(dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);

        _mockEventoService.Verify(s => s.Create(dto, TestUserId), Times.Once);
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_ConDatosValidos_DebeRetornarOk()
    {
        // Arrange
        var dto = new EventoUpdateDto
        {
            IdEvento = 1,
            NombreEvento = "Evento Actualizado",
            Fecha = DateTime.Now.AddDays(1),
            Fin = DateTime.Now.AddDays(1).AddHours(2),
            Lugar = "Nuevo Lugar",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1,
            FuncionariosGestionIds = new List<int>()
        };

        var transactionResult = new TransactionEN<EventoResponseDto>
        {
            Success = true,
            Id = 1,
            Message = "Evento actualizado correctamente",
            Data = new EventoResponseDto { IdEvento = 1, NombreEvento = "Evento Actualizado" }
        };

        _mockEventoService
            .Setup(s => s.Update(1, dto, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Update(1, dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN<EventoResponseDto>>(okResult.Value);
        Assert.True(resultData.Success);
        Assert.Equal(1, resultData.Id);

        _mockEventoService.Verify(s => s.Update(1, dto, TestUserId), Times.Once);
    }

    [Fact]
    public async Task Update_ConIdInexistente_DebeRetornarNotFound()
    {
        // Arrange
        var dto = new EventoUpdateDto
        {
            IdEvento = 999,
            NombreEvento = "Evento",
            Fecha = DateTime.Now,
            Fin = DateTime.Now.AddHours(2),
            Lugar = "Lugar",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1,
            FuncionariosGestionIds = new List<int>()
        };

        var transactionResult = new TransactionEN<EventoResponseDto>
        {
            Success = false,
            Message = "Evento no encontrado",
            Data = null
        };

        _mockEventoService
            .Setup(s => s.Update(999, dto, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Update(999, dto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);

        _mockEventoService.Verify(s => s.Update(999, dto, TestUserId), Times.Once);
    }

    [Fact]
    public async Task Update_CuandoFalla_DebeRetornarBadRequest()
    {
        // Arrange
        var dto = new EventoUpdateDto
        {
            IdEvento = 1,
            NombreEvento = "Evento",
            Fecha = DateTime.Now,
            Fin = DateTime.Now.AddHours(2),
            Lugar = "Lugar",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1,
            FuncionariosGestionIds = new List<int>()
        };

        var transactionResult = new TransactionEN<EventoResponseDto>
        {
            Success = false,
            Message = "Error al actualizar",
            Data = new EventoResponseDto()
        };

        _mockEventoService
            .Setup(s => s.Update(1, dto, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Update(1, dto);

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
        var transactionResult = new TransactionEN
        {
            Success = true,
            Message = "Evento eliminado correctamente"
        };

        _mockEventoService
            .Setup(s => s.Delete(1, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN>(okResult.Value);
        Assert.True(resultData.Success);

        _mockEventoService.Verify(s => s.Delete(1, TestUserId), Times.Once);
    }

    [Fact]
    public async Task Delete_CuandoFalla_DebeRetornarBadRequest()
    {
        // Arrange
        var transactionResult = new TransactionEN
        {
            Success = false,
            Message = "No se pudo eliminar el evento"
        };

        _mockEventoService
            .Setup(s => s.Delete(999, TestUserId))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Delete(999);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    #endregion

    #region Estatus Tests

    [Fact]
    public async Task Estatus_ConDatosValidos_DebeRetornarOk()
    {
        // Arrange
        var dto = new EstatusUpdateDto
        {
            IdsEventos = new int[] { 1, 2, 3 }
        };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Message = "Estatus actualizado correctamente"
        };

        _mockEventoService
            .Setup(s => s.UpdateEstatus(1, TestUserId, dto))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Estatus(1, dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var resultData = Assert.IsType<TransactionEN>(okResult.Value);
        Assert.True(resultData.Success);

        _mockEventoService.Verify(s => s.UpdateEstatus(1, TestUserId, dto), Times.Once);
    }

    [Fact]
    public async Task Estatus_ConEstatusNoEncontrado_DebeRetornarNotFound()
    {
        // Arrange
        var dto = new EstatusUpdateDto
        {
            IdsEventos = new int[] { 1 }
        };

        var transactionResult = new TransactionEN
        {
            Success = false,
            Message = "Estatus no encontrado"
        };

        _mockEventoService
            .Setup(s => s.UpdateEstatus(999, TestUserId, dto))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Estatus(999, dto);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(404, notFoundResult.StatusCode);
    }

    [Fact]
    public async Task Estatus_ConOtroError_DebeRetornarBadRequest()
    {
        // Arrange
        var dto = new EstatusUpdateDto
        {
            IdsEventos = new int[] { 1 }
        };

        var transactionResult = new TransactionEN
        {
            Success = false,
            Message = "Error al actualizar estatus"
        };

        _mockEventoService
            .Setup(s => s.UpdateEstatus(1, TestUserId, dto))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _controller.Estatus(1, dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
    }

    #endregion
}
