using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;
using Agenda.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Agenda.Test.Services;

public class EventoNotificationServiceTests
{
    private readonly Mock<IBackgroundEmailService> _mockEmailService;
    private readonly Mock<IDatabaseGestionService> _mockDbGestion;
    private readonly Mock<ILogger<EventoNotificationService>> _mockLogger;
    private readonly EventoNotificationService _service;

    public EventoNotificationServiceTests()
    {
        _mockEmailService = new Mock<IBackgroundEmailService>();
        _mockDbGestion = new Mock<IDatabaseGestionService>();
        _mockLogger = new Mock<ILogger<EventoNotificationService>>();

        _service = new EventoNotificationService(
            _mockEmailService.Object,
            _mockDbGestion.Object,
            _mockLogger.Object
        );
    }

    #region NotificarEventoCreado Tests

    [Fact]
    public async Task NotificarEventoCreado_ConFuncionariosValidos_DebeEnviarCorreo()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión Importante",
            fecha = DateTime.Now.AddDays(1),
            lugar = "Oficina Central",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 },
                new() { FuncionarioId = 2 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "funcionario1@test.com" },
            new() { Email = "funcionario2@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.Is<EmailMessage>(msg =>
                msg.Subject.Contains("Nuevo Evento Creado") &&
                msg.To.Length == 2 &&
                msg.IsHtml == true
            )),
            Times.Once
        );
    }

    [Fact]
    public async Task NotificarEventoCreado_SinEventosGestion_NoDebeEnviarCorreo()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión",
            EventosGestion = new List<EventoGestion>()
        };

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.IsAny<EmailMessage>()),
            Times.Never
        );
    }

    [Fact]
    public async Task NotificarEventoCreado_ConFuncionariosSinCorreo_NoDebeEnviarCorreo()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 },
                new() { FuncionarioId = 2 }
            }
        };

        var usuarios = new List<UsuarioEmail>();

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.IsAny<EmailMessage>()),
            Times.Never
        );
    }

    [Fact]
    public async Task NotificarEventoCreado_ConErrorEnBaseDatos_NoDebeLanzarExcepcion()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 }
            }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ThrowsAsync(new Exception("Error de BD"));

        // Act & Assert
        var exception = await Record.ExceptionAsync(
            () => _service.NotificarEventoCreado(eventoId, evento)
        );

        Assert.Null(exception);
    }

    #endregion

    #region NotificarEventoActualizado Tests

    [Fact]
    public async Task NotificarEventoActualizado_ConFuncionariosValidos_DebeEnviarCorreo()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión Actualizada",
            fecha = DateTime.Now.AddDays(1),
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "funcionario1@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoActualizado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.Is<EmailMessage>(msg =>
                msg.Subject.Contains("Evento Actualizado") &&
                msg.To.Length == 1
            )),
            Times.Once
        );
    }

    #endregion

    #region NotificarEventoCancelado Tests

    [Fact]
    public async Task NotificarEventoCancelado_ConFuncionariosValidos_DebeEnviarCorreo()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión Cancelada",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 },
                new() { FuncionarioId = 2 },
                new() { FuncionarioId = 3 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "func1@test.com" },
            new() { Email = "func2@test.com" },
            new() { Email = "func3@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoCancelado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.Is<EmailMessage>(msg =>
                msg.Subject.Contains("Evento Cancelado") &&
                msg.To.Length == 3
            )),
            Times.Once
        );
    }

    #endregion

    #region ObtenerCorreosFuncionarios Tests

    [Fact]
    public async Task NotificarEventoCreado_DebeEliminarCorreosDuplicados()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 },
                new() { FuncionarioId = 2 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "mismo@test.com" },
            new() { Email = "mismo@test.com" },
            new() { Email = "otro@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.Is<EmailMessage>(msg =>
                msg.To.Length == 2 && // Solo 2 correos únicos
                msg.To.Contains("mismo@test.com") &&
                msg.To.Contains("otro@test.com")
            )),
            Times.Once
        );
    }

    [Fact]
    public async Task NotificarEventoCreado_DebeIgnorarFuncionariosConIdInvalido()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 0 },
                new() { FuncionarioId = -1 },
                new() { FuncionarioId = 1 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "valido@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.Is<string>(sql => sql.Contains("IN (1)")),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.Is<EmailMessage>(msg =>
                msg.To.Length == 1
            )),
            Times.Once
        );
    }

    [Fact]
    public async Task NotificarEventoCreado_DebeIgnorarCorreosVacios()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Reunión",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 },
                new() { FuncionarioId = 2 },
                new() { FuncionarioId = 3 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "valido@test.com" },
            new() { Email = "" },
            new() { Email = "   " },
            new() { Email = null! }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        _mockEmailService.Verify(
            e => e.QueueEmail(It.Is<EmailMessage>(msg =>
                msg.To.Length == 1 &&
                msg.To[0] == "valido@test.com"
            )),
            Times.Once
        );
    }

    #endregion

    #region HTML Generation Tests

    [Fact]
    public async Task NotificarEventoCreado_DebeGenerarHTMLConDatosDelEvento()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Conferencia de Prensa",
            fecha = new DateTime(2025, 6, 15, 10, 30, 0),
            lugar = "Sala Principal",
            vestimenta = "Formal",
            nombre_contacto = "Juan Pérez",
            tel_contacto = "555-1234",
            observaciones = "Traer credencial",
            Instruccion = "Llegar 30 min antes",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "test@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        EmailMessage? capturedMessage = null;
        _mockEmailService
            .Setup(e => e.QueueEmail(It.IsAny<EmailMessage>()))
            .Callback<EmailMessage>(msg => capturedMessage = msg);

        // Act
        await _service.NotificarEventoCreado(eventoId, evento);

        // Assert
        Assert.NotNull(capturedMessage);
        Assert.Contains("Conferencia de Prensa", capturedMessage.Body);
        Assert.Contains("Sala Principal", capturedMessage.Body);
        Assert.Contains("Formal", capturedMessage.Body);
        Assert.Contains("Juan Pérez", capturedMessage.Body);
        Assert.Contains("555-1234", capturedMessage.Body);
        Assert.Contains("Traer credencial", capturedMessage.Body);
        Assert.Contains("Llegar 30 min antes", capturedMessage.Body);
    }

    [Fact]
    public async Task NotificarEventoActualizado_DebeUsarColorAzul()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Evento",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "test@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        EmailMessage? capturedMessage = null;
        _mockEmailService
            .Setup(e => e.QueueEmail(It.IsAny<EmailMessage>()))
            .Callback<EmailMessage>(msg => capturedMessage = msg);

        // Act
        await _service.NotificarEventoActualizado(eventoId, evento);

        // Assert
        Assert.NotNull(capturedMessage);
        Assert.Contains("#2196F3", capturedMessage.Body); // Color azul
        Assert.Contains("ACTUALIZADO", capturedMessage.Body);
    }

    [Fact]
    public async Task NotificarEventoCancelado_DebeUsarColorRojo()
    {
        // Arrange
        var eventoId = 100;
        var evento = new Evento
        {
            id_evento = eventoId,
            nombre_evento = "Evento",
            EventosGestion = new List<EventoGestion>
            {
                new() { FuncionarioId = 1 }
            }
        };

        var usuarios = new List<UsuarioEmail>
        {
            new() { Email = "test@test.com" }
        };

        _mockDbGestion
            .Setup(db => db.GetRowsObject<UsuarioEmail>(
                It.IsAny<string>(),
                null,
                false
            ))
            .ReturnsAsync(usuarios);

        EmailMessage? capturedMessage = null;
        _mockEmailService
            .Setup(e => e.QueueEmail(It.IsAny<EmailMessage>()))
            .Callback<EmailMessage>(msg => capturedMessage = msg);

        // Act
        await _service.NotificarEventoCancelado(eventoId, evento);

        // Assert
        Assert.NotNull(capturedMessage);
        Assert.Contains("#f44336", capturedMessage.Body); // Color rojo
        Assert.Contains("CANCELADO", capturedMessage.Body);
    }

    #endregion
}
