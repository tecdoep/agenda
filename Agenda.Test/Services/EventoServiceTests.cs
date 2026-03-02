using Agenda.Core.Dtos;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Agenda.Test.Services;

public class EventoServiceTests
{
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IEventoNotificationService> _mockNotificationService;
    private readonly Mock<ILogger<EventoService>> _mockLogger;
    private readonly Mock<IEventoRepository> _mockEventoRepository;
    private readonly Mock<IEventosSharedRepository> _mockEventoSharedRepository;
    private readonly Mock<IFuncionariosRepository> _mockFuncionarioRepository;
    private readonly Mock<IRepository<Estado>> _mockEstadoRepository;
    private readonly Mock<IRepository<Municipio>> _mockMunicipioRepository;
    private readonly Mock<IRepository<Estatus>> _mockEstatusRepository;
    private readonly Mock<IEventoGestionRepository> _mockEventoGestionRepository;
    private readonly EventoService _service;

    public EventoServiceTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockNotificationService = new Mock<IEventoNotificationService>();
        _mockLogger = new Mock<ILogger<EventoService>>();

        _mockEventoRepository = new Mock<IEventoRepository>();
        _mockEventoSharedRepository = new Mock<IEventosSharedRepository>();
        _mockFuncionarioRepository = new Mock<IFuncionariosRepository>();
        _mockEstadoRepository = new Mock<IRepository<Estado>>();
        _mockMunicipioRepository = new Mock<IRepository<Municipio>>();
        _mockEstatusRepository = new Mock<IRepository<Estatus>>();
        _mockEventoGestionRepository = new Mock<IEventoGestionRepository>();

        // Setup repository manager
        _mockRepositoryManager.Setup(rm => rm.EventoRepository).Returns(_mockEventoRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EventoSharedRepository).Returns(_mockEventoSharedRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.FuncionarioRepository).Returns(_mockFuncionarioRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EstadoRepository).Returns(_mockEstadoRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.MunicipioRepository).Returns(_mockMunicipioRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EstatusRepository).Returns(_mockEstatusRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EventoGestionRepository).Returns(_mockEventoGestionRepository.Object);

        _service = new EventoService(
            _mockRepositoryManager.Object,
            _mockNotificationService.Object,
            _mockLogger.Object
        );
    }

    #region Create Tests

    [Fact]
    public async Task Create_ConDatosValidos_DebeRetornarExito()
    {
        // Arrange
        var userId = "user123";
        var dto = new EventoCreateDto
        {
            NombreEvento = "Reunión Importante",
            Fecha = DateTime.Now.AddDays(1),
            Fin = DateTime.Now.AddDays(1).AddHours(2),
            Lugar = "Oficina Central",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1,
            FuncionariosGestionIds = new List<int>()
        };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Id = 100,
            Message = "Evento creado correctamente"
        };

        _mockEventoRepository
            .Setup(r => r.Insert(It.IsAny<Evento>()))
            .ReturnsAsync(transactionResult);

        _mockEventoRepository
            .Setup(r => r.GetById(100, userId))
            .ReturnsAsync(new Evento { id_evento = 100, nombre_evento = "Reunión Importante" });

        SetupRelationshipMocks();

        // Act
        var result = await _service.Create(dto, userId);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(100, result.Id);
        Assert.NotNull(result.Data);
        Assert.Equal("Evento creado correctamente", result.Message);

        _mockEventoRepository.Verify(r => r.Insert(It.IsAny<Evento>()), Times.Once);
        _mockNotificationService.Verify(
            n => n.NotificarEventoCreado(100, It.IsAny<Evento>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Create_CuandoFallaInsercion_DebeRetornarError()
    {
        // Arrange
        var userId = "user123";
        var dto = new EventoCreateDto
        {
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

        var transactionResult = new TransactionEN
        {
            Success = false,
            Message = "Error al insertar en la base de datos"
        };

        _mockEventoRepository
            .Setup(r => r.Insert(It.IsAny<Evento>()))
            .ReturnsAsync(transactionResult);

        // Act
        var result = await _service.Create(dto, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Error al insertar en la base de datos", result.Message);
        Assert.Equal(0, result.Id);

        _mockEventoRepository.Verify(r => r.Insert(It.IsAny<Evento>()), Times.Once);
        _mockNotificationService.Verify(
            n => n.NotificarEventoCreado(It.IsAny<int>(), It.IsAny<Evento>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Create_ConFuncionariosGestion_DebeAsignarlos()
    {
        // Arrange
        var userId = "user123";
        var dto = new EventoCreateDto
        {
            NombreEvento = "Evento con gestión",
            Fecha = DateTime.Now,
            Fin = DateTime.Now.AddHours(2),
            Lugar = "Lugar",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1,
            FuncionariosGestionIds = new List<int> { 10, 20, 30 }
        };

        var transactionResult = new TransactionEN
        {
            Success = true,
            Id = 200
        };

        _mockEventoRepository
            .Setup(r => r.Insert(It.IsAny<Evento>()))
            .ReturnsAsync(transactionResult);

        _mockEventoRepository
            .Setup(r => r.GetById(200, userId))
            .ReturnsAsync(new Evento { id_evento = 200 });

        _mockEventoGestionRepository
            .Setup(r => r.SetAgendaGestion(It.IsAny<Evento>()))
            .ReturnsAsync(new List<int> { 1, 2, 3 });

        SetupRelationshipMocks();

        // Act
        var result = await _service.Create(dto, userId);

        // Assert
        Assert.True(result.Success);

        _mockEventoGestionRepository.Verify(
            r => r.SetAgendaGestion(It.IsAny<Evento>()),
            Times.Once
        );

        _mockEventoGestionRepository.Verify(
            r => r.SetFuncionariosGestion(
                200,
                It.Is<List<int>>(list => list.SequenceEqual(new[] { 10, 20, 30 })),
                It.IsAny<List<int>>()
            ),
            Times.Once
        );
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_ConDatosValidos_DebeRetornarExito()
    {
        // Arrange
        var userId = "user123";
        var eventoId = 100;
        var dto = new EventoUpdateDto
        {
            IdEvento = eventoId,
            NombreEvento = "Evento Actualizado",
            Fecha = DateTime.Now.AddDays(2),
            Fin = DateTime.Now.AddDays(2).AddHours(2),
            Lugar = "Lugar",
            IdFuncionario = 1,
            IdEstado = 1,
            IdMunicipio = 1,
            IdLocalidad = 1,
            FuncionariosGestionIds = new List<int>()
        };

        var eventoExistente = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Evento Original"
        };

        _mockEventoRepository
            .Setup(r => r.GetById(eventoId, userId))
            .ReturnsAsync(eventoExistente);

        _mockEventoRepository
            .Setup(r => r.Update(It.IsAny<Evento>(), eventoExistente))
            .ReturnsAsync(new TransactionEN { Success = true, Id = eventoId });

        SetupRelationshipMocks();

        // Act
        var result = await _service.Update(eventoId, dto, userId);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(eventoId, result.Id);

        _mockEventoRepository.Verify(
            r => r.Update(It.IsAny<Evento>(), eventoExistente),
            Times.Once
        );

        _mockNotificationService.Verify(
            n => n.NotificarEventoActualizado(eventoId, It.IsAny<Evento>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Update_CuandoEventoNoExiste_DebeRetornarError()
    {
        // Arrange
        var userId = "user123";
        var eventoId = 999;
        var dto = new EventoUpdateDto
        {
            IdEvento = eventoId,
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

        _mockEventoRepository
            .Setup(r => r.GetById(eventoId, userId))
            .ReturnsAsync((Evento?)null);

        // Act
        var result = await _service.Update(eventoId, dto, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Evento no encontrado", result.Message);
        Assert.Equal(eventoId, result.Id);

        _mockEventoRepository.Verify(
            r => r.Update(It.IsAny<Evento>(), It.IsAny<Evento>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Update_CuandoFallaActualizacion_DebeRetornarError()
    {
        // Arrange
        var userId = "user123";
        var eventoId = 100;
        var dto = new EventoUpdateDto
        {
            IdEvento = eventoId,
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

        var eventoExistente = new Evento { id_evento = eventoId };

        _mockEventoRepository
            .Setup(r => r.GetById(eventoId, userId))
            .ReturnsAsync(eventoExistente);

        _mockEventoRepository
            .Setup(r => r.Update(It.IsAny<Evento>(), eventoExistente))
            .ReturnsAsync(new TransactionEN
            {
                Success = false,
                Message = "Error al actualizar"
            });

        // Act
        var result = await _service.Update(eventoId, dto, userId);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Error al actualizar", result.Message);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public async Task GetById_CuandoEventoExiste_DebeRetornarEvento()
    {
        // Arrange
        var userId = "user123";
        var eventoId = 100;

        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Evento Test",
            funcionario_id = 1,
            idEstado = 1,
            idMpio = 1,
            idEstatus = 1
        };

        _mockEventoRepository
            .Setup(r => r.GetById(eventoId, userId))
            .ReturnsAsync(evento);

        SetupRelationshipMocks();

        // Act
        var result = await _service.GetById(eventoId, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(eventoId, result.IdEvento);
        Assert.Equal("Evento Test", result.NombreEvento);
    }

    [Fact]
    public async Task GetById_CuandoEventoNoExiste_DebeRetornarNull()
    {
        // Arrange
        var userId = "user123";
        var eventoId = 999;

        _mockEventoRepository
            .Setup(r => r.GetById(eventoId, userId))
            .ReturnsAsync((Evento?)null);

        // Act
        var result = await _service.GetById(eventoId, userId);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region LoadAllEvents Tests

    [Fact]
    public async Task LoadAllEvents_DebeRetornarEventosDelUsuarioYCompartidos()
    {
        // Arrange
        var userId = "user123";

        var eventosOwner = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento 1", funcionario_id = 1, idEstado = 1, idMpio = 1, idEstatus = 1 }
        };

        var eventosShared = new List<Evento>
        {
            new() { id_evento = 2, nombre_evento = "Evento 2", funcionario_id = 1, idEstado = 1, idMpio = 1, idEstatus = 1 }
        };

        _mockEventoRepository
            .Setup(r => r.GetAll(userId))
            .ReturnsAsync(eventosOwner);

        _mockEventoSharedRepository
            .Setup(r => r.GetByUser(userId))
            .ReturnsAsync(eventosShared);

        SetupRelationshipMocks();

        // Act
        var result = await _service.LoadAllEvents(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    #endregion

    #region LoadTodayAndTwoDays Tests

    [Fact]
    public async Task LoadTodayAndTwoDays_DebeRetornarEventosProximos()
    {
        // Arrange
        var userId = "user123";

        var eventosOwner = new List<Evento>
        {
            new() { id_evento = 1, fecha = DateTime.Today, funcionario_id = 1, idEstado = 1, idMpio = 1, idEstatus = 1 }
        };

        var eventosShared = new List<Evento>
        {
            new() { id_evento = 2, fecha = DateTime.Today.AddDays(1), funcionario_id = 1, idEstado = 1, idMpio = 1, idEstatus = 1 }
        };

        _mockEventoRepository
            .Setup(r => r.GetTodayTomorroAndTwoDays(userId))
            .ReturnsAsync(eventosOwner);

        _mockEventoSharedRepository
            .Setup(r => r.GetByUserAndDate(userId))
            .ReturnsAsync(eventosShared);

        SetupRelationshipMocks();

        // Act
        var result = await _service.LoadTodayAndTwoDays(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    #endregion

    #region Helper Methods

    private void SetupRelationshipMocks()
    {
        _mockFuncionarioRepository
            .Setup(r => r.GetById(It.IsAny<int>()))
            .ReturnsAsync(new Funcionario { IdFuncionario = 1, NombreFuncionario = "Juan" });

        _mockFuncionarioRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<Funcionario>
            {
                new() { IdFuncionario = 1, NombreFuncionario = "Juan" }
            });

        _mockEstadoRepository
            .Setup(r => r.GetById(It.IsAny<int>()))
            .ReturnsAsync(new Estado { idEstado = 1, estado = "Chiapas" });

        _mockEstadoRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<Estado>
            {
                new() { idEstado = 1, estado = "Chiapas" }
            });

        _mockMunicipioRepository
            .Setup(r => r.GetById(It.IsAny<int>()))
            .ReturnsAsync(new Municipio { idMpio = 1, municipio = "Tuxtla" });

        _mockMunicipioRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<Municipio>
            {
                new() { idMpio = 1, municipio = "Tuxtla" }
            });

        _mockEstatusRepository
            .Setup(r => r.GetById(It.IsAny<int>()))
            .ReturnsAsync(new Estatus { Id = 1, Nombre = "Activo" });

        _mockEstatusRepository
            .Setup(r => r.GetAll())
            .ReturnsAsync(new List<Estatus>
            {
                new() { Id = 1, Nombre = "Activo" }
            });

        _mockEventoGestionRepository
            .Setup(r => r.GetGestionByEvent(It.IsAny<int>()))
            .ReturnsAsync(new List<EventoGestion>());
    }

    #endregion
}
