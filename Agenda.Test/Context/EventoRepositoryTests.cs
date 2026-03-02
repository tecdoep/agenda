using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;
using Agenda.Db.Repositories;
using Moq;

namespace Agenda.Test.Context;

public class EventoRepositoryTests
{
    private readonly Mock<IDatabaseService> _mockDb;
    private readonly Mock<IDatabaseGestionService> _mockDbGestion;
    private readonly EventoRepository _repository;

    public EventoRepositoryTests()
    {
        _mockDb = new Mock<IDatabaseService>();
        _mockDbGestion = new Mock<IDatabaseGestionService>();
        _repository = new EventoRepository(_mockDb.Object, _mockDbGestion.Object);
    }

    [Fact]
    public async Task GetAll_DebeRetornarTodosLosEventos()
    {
        // Arrange
        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento 1", fecha = DateTime.Now },
            new() { id_evento = 2, nombre_evento = "Evento 2", fecha = DateTime.Now.AddDays(1) }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.IsAny<string>(),
            null,
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.Equal("Evento 1", result.First().nombre_evento);

        _mockDb.Verify(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql => sql.Contains("select id_evento")),
            null,
            false
        ), Times.Once);
    }

    [Fact]
    public async Task GetAll_CuandoNoHayEventos_DebeRetornarListaVacia()
    {
        // Arrange
        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.IsAny<string>(),
            null,
            false
        )).ReturnsAsync(new List<Evento>());

        // Act
        var result = await _repository.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetById_ConIdValido_DebeRetornarEvento()
    {
        // Arrange
        var expectedEvento = new Evento
        {
            id_evento = 1,
            nombre_evento = "Evento Test",
            fecha = DateTime.Now
        };

        _mockDb.Setup(db => db.GetRow<Evento>(
            It.IsAny<string>(),
            It.Is<Dictionary<string, object>>(p => (int)p["@id"] == 1),
            false
        )).ReturnsAsync(expectedEvento);

        // Act
        var result = await _repository.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.id_evento);
        Assert.Equal("Evento Test", result.nombre_evento);

        _mockDb.Verify(db => db.GetRow<Evento>(
            It.Is<string>(sql => sql.Contains("where id_evento=@id")),
            It.Is<Dictionary<string, object>>(p => (int)p["@id"] == 1),
            false
        ), Times.Once);
    }

    [Fact]
    public async Task GetById_ConIdInexistente_DebeRetornarNull()
    {
        // Arrange
        _mockDb.Setup(db => db.GetRow<Evento>(
            It.IsAny<string>(),
            It.IsAny<Dictionary<string, object>>(),
            false
        )).ReturnsAsync((Evento?)null);

        // Act
        var result = await _repository.GetById(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetTodayTomorroAndTwoDays_DebeRetornarEventosProximos()
    {
        // Arrange
        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento Hoy", fecha = DateTime.Today },
            new() { id_evento = 2, nombre_evento = "Evento Mañana", fecha = DateTime.Today.AddDays(1) }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.IsAny<string>(),
            null,
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetTodayTomorroAndTwoDays();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());

        _mockDb.Verify(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql => sql.Contains("DATEDIFF(day,GETDATE(),fecha) between 0 and 2")),
            null,
            false
        ), Times.Once);
    }


    [Fact]
    public async Task FuncionariosGestion_DebeRetornarListaDeFuncionarios()
    {
        // Arrange
        var expectedFuncionarios = new List<FuncionarioGestion>
        {
            new() { idFun = 1, Funcionario = "Juan Pérez", Cargo = "Director" },
            new() { idFun = 2, Funcionario = "María García", Cargo = "Subdirectora" }
        };

        _mockDbGestion.Setup(db => db.GetRowsObject<FuncionarioGestion>(
            It.IsAny<string>(),
            null,
            false
        )).ReturnsAsync(expectedFuncionarios);

        // Act
        var result = await _repository.FuncionariosGestion();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.Equal("Juan Pérez", result.First().Funcionario);
    }

    [Fact]
    public async Task Insert_ConEventoValido_DebeInsertarCorrectamente()
    {
        // Arrange
        var nuevoEvento = new Evento
        {
            nombre_evento = "Nuevo Evento",
            fecha = DateTime.Now,
            fin = DateTime.Now.AddHours(2),
            lugar = "Auditorio",
            nombre_contacto = "Juan Pérez",
            tel_contacto = "1234567890",
            idEstado = 1,
            idMpio = 1,
            idLocalidad = 1,
            funcionario = 1,
            tel_funcionario = "9876543210",
            tipo_vestimenta = 1,
            observaciones = "Evento importante",
            fungestion = new[] { "1", "2" },
            color = "#FF5733"
        };

        var transactionResult = new TransactionEN { Id = 100, Success = true };

        _mockDb.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("insert into TB_EVENTO")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        )).ReturnsAsync(transactionResult);

        _mockDbGestion.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("insert into P_Agenda")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        )).ReturnsAsync(new TransactionEN { Id = 200, Success = true });

        _mockDb.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("INSERT INTO Evento_Gestion")),
            It.IsAny<Dictionary<string, object>>(),
            false,
            false
        )).ReturnsAsync(new TransactionEN { Success = true });

        // Act
        var result = await _repository.Insert(nuevoEvento);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(true, result.Success);
        Assert.Equal(100, result.Id);

        _mockDb.Verify(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("insert into TB_EVENTO")),
            It.Is<Dictionary<string, object>>(p => p["@nombre"].ToString() == "Nuevo Evento"),
            true,
            false
        ), Times.Once);

        _mockDbGestion.Verify(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("insert into P_Agenda")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        ), Times.Exactly(2)); // Dos funcionarios
    }

    [Fact]
    public async Task Insert_SinFuncionariosGestion_DebeInsertarSoloEvento()
    {
        // Arrange
        var nuevoEvento = new Evento
        {
            nombre_evento = "Evento Simple",
            fecha = DateTime.Now,
            fungestion = Array.Empty<string>()
        };

        _mockDb.Setup(db => db.ExecuteIUD(
            It.IsAny<string>(),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        )).ReturnsAsync(new TransactionEN { Id = 101, Success = true });

        // Act
        var result = await _repository.Insert(nuevoEvento);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(true, result.Success);

        _mockDbGestion.Verify(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("insert into P_Agenda")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        ), Times.Never);
    }

    [Fact]
    public async Task Update_ConCambiosEnDatos_DebeActualizarCorrectamente()
    {
        // Arrange
        var eventoExistente = new Evento
        {
            id_evento = 1,
            nombre_evento = "Evento Original",
            fungestion = new[] { "1", "2" }
        };

        var eventoActualizado = new Evento
        {
            id_evento = 1,
            nombre_evento = "Evento Actualizado",
            fecha = DateTime.Now,
            fin = DateTime.Now.AddHours(2),
            fungestion = new[] { "1", "2" }
        };

        _mockDb.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("update TB_EVENTO")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        )).ReturnsAsync(new TransactionEN { Success = true });

        _mockDb.Setup(db => db.GetRowsObject<AgendaGestion>(
            It.IsAny<string>(),
            It.IsAny<Dictionary<string, object>>(),
            false
        )).ReturnsAsync(new List<AgendaGestion>
        {
            new() { agenda_id = 200 },
            new() { agenda_id = 201 }
        });

        _mockDbGestion.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("UPDATE P_Agenda")),
            It.IsAny<Dictionary<string, object>>(),
            false,
            false
        )).ReturnsAsync(new TransactionEN { Success = true });

        // Act
        var result = await _repository.Update(eventoActualizado, eventoExistente);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(true, result.Success);

        _mockDb.Verify(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("update TB_EVENTO")),
            It.Is<Dictionary<string, object>>(p => p["@nombre"].ToString() == "Evento Actualizado"),
            true,
            false
        ), Times.Once);
    }

    [Fact]
    public async Task Update_ConCambioEnFuncionarios_DebeRecrearRelaciones()
    {
        // Arrange
        var eventoExistente = new Evento
        {
            id_evento = 1,
            fungestion = new[] { "1", "2" }
        };

        var eventoActualizado = new Evento
        {
            id_evento = 1,
            nombre_evento = "Evento",
            fecha = DateTime.Now,
            fin = DateTime.Now.AddHours(2),
            fungestion = new[] { "1", "3" },
            color = "#000000"
        };

        _mockDb.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("update TB_EVENTO")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        )).ReturnsAsync(new TransactionEN { Success = true });

        _mockDb.Setup(db => db.GetRowsObject<AgendaGestion>(
            It.IsAny<string>(),
            It.IsAny<Dictionary<string, object>>(),
            false
        )).ReturnsAsync(new List<AgendaGestion>
        {
            new() { agenda_id = 200 },
            new() { agenda_id = 201 }
        });

        _mockDbGestion.Setup(db => db.ExecuteIUD(
            It.IsAny<string>(),
            It.IsAny<Dictionary<string, object>>(),
            It.IsAny<bool>(),
            false
        )).ReturnsAsync(new TransactionEN { Success = true, Id = 300 });

        _mockDb.Setup(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("DELETE FROM Evento_Gestion")),
            It.IsAny<Dictionary<string, object>>(),
            false,
            false
        )).ReturnsAsync(new TransactionEN { Success = true });

        // Act
        var result = await _repository.Update(eventoActualizado, eventoExistente);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(true, result.Success);

        _mockDb.Verify(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("DELETE FROM Evento_Gestion")),
            It.IsAny<Dictionary<string, object>>(),
            false,
            false
        ), Times.Once);

        _mockDbGestion.Verify(db => db.ExecuteIUD(
            It.Is<string>(sql => sql.Contains("insert into P_Agenda")),
            It.IsAny<Dictionary<string, object>>(),
            true,
            false
        ), Times.Exactly(2));
    }

    [Fact]
    public async Task GetFiltered_SinFiltros_DebeRetornarTodosLosEventos()
    {
        // Arrange
        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento 1" },
            new() { id_evento = 2, nombre_evento = "Evento 2" }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.IsAny<string>(),
            It.IsAny<Dictionary<string, object>>(),
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetFiltered();
        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetFiltered_ConEstado_DebeFiltrarPorEstado()
    {
        // Arrange
        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, idEstado = 5, nombre_evento = "Evento Chiapas" }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql => sql.Contains("idEstado = @idEstado")),
            It.Is<Dictionary<string, object>>(p => (int)p["@idEstado"] == 5),
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetFiltered(idEstado: 5);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(5, result.First().idEstado);
    }

    [Fact]
    public async Task GetFiltered_ConRangoFechas_DebeFiltrarPorFechas()
    {
        // Arrange
        var from = new DateTime(2025, 1, 1);
        var to = new DateTime(2025, 1, 31);

        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, fecha = new DateTime(2025, 1, 15) }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql => sql.Contains("fecha BETWEEN @from AND @to")),
            It.Is<Dictionary<string, object>>(p =>
                ((DateTime)p["@from"]).Date == from.Date &&
                ((DateTime)p["@to"]).Date == to.Date.AddDays(1).AddTicks(-1).Date
            ),
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetFiltered(from: from, to: to);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public async Task GetFiltered_ConMunicipios_DebeFiltrarPorMunicipios()
    {
        // Arrange
        var municipios = new[] { 1, 2, 3 };
        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, idMpio = 1 },
            new() { id_evento = 2, idMpio = 2 }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql => sql.Contains("idMpio in (@idsMpio)")),
            It.Is<Dictionary<string, object>>(p => p.ContainsKey("@idsMpio")),
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetFiltered(idMpio: municipios);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetFiltered_ConBusqueda_DebeFiltrarPorTexto()
    {
        // Arrange
        var searchTerm = "Conferencia";
        var expectedEventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Conferencia de Prensa" }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql => sql.Contains("nombre_evento LIKE @search")),
            It.Is<Dictionary<string, object>>(p =>
                p["@search"].ToString()!.Contains(searchTerm)
            ),
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetFiltered(search: searchTerm);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Contains("Conferencia", result.First().nombre_evento);
    }

    [Fact]
    public async Task GetFiltered_ConMultiplesFiltros_DebeAplicarTodosLosFiltros()
    {
        // Arrange
        var expectedEventos = new List<Evento>
        {
            new()
            {
                id_evento = 1,
                idEstado = 5,
                idMpio = 10,
                nombre_evento = "Evento Específico",
                fecha = new DateTime(2025, 6, 15)
            }
        };

        _mockDb.Setup(db => db.GetRowsObject<Evento>(
            It.Is<string>(sql =>
                sql.Contains("idEstado = @idEstado") &&
                sql.Contains("idMpio in (@idsMpio)") &&
                sql.Contains("nombre_evento LIKE @search") &&
                sql.Contains("fecha BETWEEN @from AND @to")
            ),
            It.IsAny<Dictionary<string, object>>(),
            false
        )).ReturnsAsync(expectedEventos);

        // Act
        var result = await _repository.GetFiltered(
            idEstado: 5,
            idMpio: new[] { 10 },
            search: "Específico",
            from: new DateTime(2025, 6, 1),
            to: new DateTime(2025, 6, 30)
        );

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
    }
}
