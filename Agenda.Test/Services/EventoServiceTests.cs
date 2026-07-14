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
    private readonly Mock<IEventoRelationshipLoader> _mockRelationshipLoader;
    private readonly Mock<IEventoGestionManager> _mockGestionManager;
    private readonly Mock<ILogger<EventoService>> _mockLogger;
    private readonly Mock<IEventoRepository> _mockEventoRepository;
    private readonly Mock<IEventosSharedRepository> _mockEventoSharedRepository;
    private readonly Mock<IRepository<Estatus>> _mockEstatusRepository;
    private readonly Mock<IEventoGestionRepository> _mockEventoGestionRepository;
    private readonly EventoService _service;

    public EventoServiceTests()
    {
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockRelationshipLoader = new Mock<IEventoRelationshipLoader>();
        _mockGestionManager = new Mock<IEventoGestionManager>();
        _mockLogger = new Mock<ILogger<EventoService>>();

        _mockEventoRepository = new Mock<IEventoRepository>();
        _mockEventoSharedRepository = new Mock<IEventosSharedRepository>();
        _mockEstatusRepository = new Mock<IRepository<Estatus>>();
        _mockEventoGestionRepository = new Mock<IEventoGestionRepository>();

        _mockRepositoryManager.Setup(rm => rm.EventoRepository).Returns(_mockEventoRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EventoSharedRepository).Returns(_mockEventoSharedRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EstatusRepository).Returns(_mockEstatusRepository.Object);
        _mockRepositoryManager.Setup(rm => rm.EventoGestionRepository).Returns(_mockEventoGestionRepository.Object);

        _mockRelationshipLoader
            .Setup(r => r.LoadRelationshipsAsync(It.IsAny<Evento>()))
            .Returns(Task.CompletedTask);

        _mockRelationshipLoader
            .Setup(r => r.LoadRelationshipsBatchAsync(It.IsAny<List<Evento>>()))
            .ReturnsAsync((List<Evento> eventos) => eventos);

        _service = new EventoService(
            _mockRepositoryManager.Object,
            _mockRelationshipLoader.Object,
            _mockGestionManager.Object,
            _mockLogger.Object
        );
    }

    #region Create Tests

    [Fact]
    public async Task Create_ConDatosValidos_DebeRetornarExito()
    {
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

        var result = await _service.Create(dto, userId);

        Assert.True(result.Success);
        Assert.Equal(100, result.Id);
        Assert.NotNull(result.Data);
        Assert.Equal("Evento creado correctamente", result.Message);

        _mockEventoRepository.Verify(r => r.Insert(It.IsAny<Evento>()), Times.Once);
    }

    [Fact]
    public async Task Create_CuandoFallaInsercion_DebeRetornarError()
    {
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

        var result = await _service.Create(dto, userId);

        Assert.False(result.Success);
        Assert.Equal("Error al insertar en la base de datos", result.Message);
        Assert.Equal(0, result.Id);

        _mockEventoRepository.Verify(r => r.Insert(It.IsAny<Evento>()), Times.Once);
    }

    [Fact]
    public async Task Create_ConFuncionariosGestion_DebeAsignarlos()
    {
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

        var result = await _service.Create(dto, userId);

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

        _mockRelationshipLoader
            .Setup(r => r.LoadRelationshipsAsync(It.Is<Evento>(e => e.id_evento == eventoId)))
            .Returns(Task.CompletedTask);

        var result = await _service.Update(eventoId, dto, userId);

        Assert.True(result.Success);
        Assert.Equal(eventoId, result.Id);

        _mockEventoRepository.Verify(
            r => r.Update(It.IsAny<Evento>(), eventoExistente),
            Times.Once
        );
    }

    [Fact]
    public async Task Update_CuandoEventoNoExiste_DebeRetornarError()
    {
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

        var result = await _service.Update(eventoId, dto, userId);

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

        var result = await _service.Update(eventoId, dto, userId);

        Assert.False(result.Success);
        Assert.Equal("Error al actualizar", result.Message);
    }

    #endregion

    #region GetById Tests

    [Fact]
    public async Task GetById_CuandoEventoExiste_DebeRetornarEvento()
    {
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

        var result = await _service.GetById(eventoId, userId);

        Assert.NotNull(result);
        Assert.Equal(eventoId, result.IdEvento);
        Assert.Equal("Evento Test", result.NombreEvento);
    }

    [Fact]
    public async Task GetById_CuandoEventoNoExiste_DebeRetornarNull()
    {
        var userId = "user123";
        var eventoId = 999;

        _mockEventoRepository
            .Setup(r => r.GetById(eventoId, userId))
            .ReturnsAsync((Evento?)null);

        var result = await _service.GetById(eventoId, userId);

        Assert.Null(result);
    }

    #endregion

    #region LoadAllEvents Tests

    [Fact]
    public async Task LoadAllEvents_DebeRetornarEventosDelUsuarioYCompartidos()
    {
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

        var result = await _service.LoadAllEvents(userId);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    #endregion

    #region LoadTodayAndTwoDays Tests

    [Fact]
    public async Task LoadTodayAndTwoDays_DebeRetornarEventosProximos()
    {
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

        var result = await _service.LoadTodayAndTwoDays(userId);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    #endregion
}
