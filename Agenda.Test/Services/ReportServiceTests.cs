using Agenda.Core.Dtos;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Infrastructure.Services;
using Moq;

namespace Agenda.Test.Services;

public class ReportServiceTests
{
    private readonly Mock<IReportGeneratorFactory> _mockFactory;
    private readonly Mock<IDbRepositoryManager> _mockRepositoryManager;
    private readonly Mock<IEventoRepository> _mockEventoRepository;
    private readonly Mock<IReportGenerator> _mockReportGenerator;
    private readonly ReportService _service;

    public ReportServiceTests()
    {
        _mockFactory = new Mock<IReportGeneratorFactory>();
        _mockRepositoryManager = new Mock<IDbRepositoryManager>();
        _mockEventoRepository = new Mock<IEventoRepository>();
        _mockReportGenerator = new Mock<IReportGenerator>();

        _mockRepositoryManager.Setup(rm => rm.EventoRepository)
            .Returns(_mockEventoRepository.Object);

        _mockFactory.Setup(f => f.GetGenerator(It.IsAny<ReportFormat>()))
            .Returns(_mockReportGenerator.Object);

        _service = new ReportService(_mockFactory.Object, _mockRepositoryManager.Object);
    }


    [Fact]
    public async Task GenerateReportAsync_ConPeriodoToday_DebeCalcularFechasCorrectamente()
    {
        // Arrange
        var today = DateTime.Today;
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento Hoy", fecha = today }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == today),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == today),
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 1, 2, 3 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);
        Assert.Equal(3, result.content.Length);
        Assert.Equal("application/pdf", result.contentType);
        Assert.Contains("pdf", result.fileName);
        Assert.Contains("report_pdf", result.fileName);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == today),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == today),
            1, 1000
        ), Times.Once);
    }



    [Fact]
    public async Task GenerateReportAsync_ConPeriodoTomorrow_DebeCalcularFechasCorrectamente()
    {
        // Arrange
        var tomorrow = DateTime.Today.AddDays(1);
        var request = new ReportRequest
        {
            Period = ReportPeriod.Tomorrow,
            Format = ReportFormat.Word,
            TipoReporte = TipoReporte.General
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento Mañana", fecha = tomorrow }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == tomorrow),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == tomorrow),
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 4, 5, 6 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.Equal("application/vnd.openxmlformats-officedocument.wordprocessingml.document", result.contentType);
        Assert.Contains("docx", result.fileName);
        Assert.Contains("report_word", result.fileName);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == tomorrow),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == tomorrow),
            1, 1000
        ), Times.Once);
    }


    [Fact]
    public async Task GenerateReportAsync_ConPeriodoTwoDays_DebeCalcularFechasCorrectamente()
    {
        // Arrange
        var twoDaysFromNow = DateTime.Today.AddDays(2);
        var request = new ReportRequest
        {
            Period = ReportPeriod.TwoDays,
            Format = ReportFormat.Excel,
            TipoReporte = TipoReporte.Agenda
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento en 2 días", fecha = twoDaysFromNow }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == twoDaysFromNow),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == twoDaysFromNow),
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 7, 8, 9 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.contentType);
        Assert.Contains("xlsx", result.fileName);
        Assert.Contains("report_excel", result.fileName);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == twoDaysFromNow),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == twoDaysFromNow),
            1, 1000
        ), Times.Once);
    }


    [Fact]
    public async Task GenerateReportAsync_ConPeriodoWeek_DebeCalcularFechasCorrectamente()
    {
        // Arrange
        var today = DateTime.Today;
        var diff = (int)today.DayOfWeek;
        var startOfWeek = today.AddDays(-diff);
        var endOfWeek = startOfWeek.AddDays(6);

        var request = new ReportRequest
        {
            Period = ReportPeriod.Week,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento Semana", fecha = today }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == startOfWeek),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == endOfWeek),
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 10, 11, 12 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);
        Assert.Equal("application/pdf", result.contentType);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == startOfWeek),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == endOfWeek),
            1, 1000
        ), Times.Once);
    }


    [Fact]
    public async Task GenerateReportAsync_ConPeriodoMonth_DebeCalcularFechasCorrectamente()
    {
        // Arrange
        var today = DateTime.Today;
        var startOfMonth = new DateTime(today.Year, today.Month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

        var request = new ReportRequest
        {
            Period = ReportPeriod.Month,
            Format = ReportFormat.Word,
            TipoReporte = TipoReporte.General
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento del Mes", fecha = today }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == startOfMonth),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == endOfMonth),
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 13, 14, 15 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);
        Assert.Equal("application/vnd.openxmlformats-officedocument.wordprocessingml.document", result.contentType);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == startOfMonth),
            It.Is<DateTime?>(d => d.HasValue && d.Value.Date == endOfMonth),
            1, 1000
        ), Times.Once);
    }

    [Fact]
    public async Task GenerateReportAsync_ConFechasPersonalizadas_DebeUsarFechasProporcionadas()
    {
        // Arrange
        var customFrom = new DateTime(2025, 6, 1);
        var customTo = new DateTime(2025, 6, 30);

        var request = new ReportRequest
        {
            From = customFrom,
            To = customTo,
            Format = ReportFormat.Excel,
            TipoReporte = TipoReporte.Actividades
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento Junio", fecha = new DateTime(2025, 6, 15) }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            customFrom, customTo,
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 16, 17, 18 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.contentType);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            customFrom, customTo,
            1, 1000
        ), Times.Once);
    }

    [Fact]
    public async Task GenerateReportAsync_ConSoloFechaFrom_DebeUsarSoloFrom()
    {
        // Arrange
        var customFrom = new DateTime(2025, 1, 1);

        var request = new ReportRequest
        {
            From = customFrom,
            To = null,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.General
        };

        var eventos = new List<Evento>();

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            null, null, null, null,
            customFrom, null,
            1, 1000
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 19, 20 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            null, null, null, null,
            customFrom, null,
            1, 1000
        ), Times.Once);
    }

    [Fact]
    public async Task GenerateReportAsync_ConFiltrosCompletos_DebeAplicarTodosLosFiltros()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades,
            IdEstado = 5,
            IdMpio = new[] { 10, 20 },
            IdLocalidad = 100,
            Search = "conferencia",
            Page = 2,
            PageSize = 50
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Conferencia de Prensa" }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            5,
            It.Is<int[]>(arr => arr.Length == 2 && arr[0] == 10 && arr[1] == 20),
            100,
            "conferencia",
            It.IsAny<DateTime?>(),
            It.IsAny<DateTime?>(),
            2,
            50
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 21, 22 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            5,
            It.Is<int[]>(arr => arr.Length == 2),
            100,
            "conferencia",
            It.IsAny<DateTime?>(),
            It.IsAny<DateTime?>(),
            2,
            50
        ), Times.Once);
    }

    [Fact]
    public async Task GenerateReportAsync_ConFormatoWord_DebeRetornarContentTypeYExtensionCorrectos()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Word,
            TipoReporte = TipoReporte.Actividades
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 23 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.Equal("application/vnd.openxmlformats-officedocument.wordprocessingml.document", result.contentType);
        Assert.EndsWith(".docx", result.fileName);
        Assert.Contains("report_word", result.fileName);
    }

    [Fact]
    public async Task GenerateReportAsync_ConFormatoExcel_DebeRetornarContentTypeYExtensionCorrectos()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Excel,
            TipoReporte = TipoReporte.General
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 24 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.contentType);
        Assert.EndsWith(".xlsx", result.fileName);
        Assert.Contains("report_excel", result.fileName);
    }

    [Fact]
    public async Task GenerateReportAsync_ConFormatoPdf_DebeRetornarContentTypeYExtensionCorrectos()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Agenda
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 25 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.Equal("application/pdf", result.contentType);
        Assert.EndsWith(".pdf", result.fileName);
        Assert.Contains("report_pdf", result.fileName);
    }


    [Fact]
    public async Task GenerateReportAsync_DebeGenerarNombreDeArchivoConTimestamp()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 26 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.Matches(@"^report_pdf_\d{12}\.pdf$", result.fileName);
    }


    [Fact]
    public async Task GenerateReportAsync_DebeUsarFactoryParaObtenerGeneradorCorrecto()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Excel,
            TipoReporte = TipoReporte.Actividades
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 27 });

        // Act
        await _service.GenerateReportAsync(request);

        // Assert
        _mockFactory.Verify(f => f.GetGenerator(ReportFormat.Excel), Times.Once);
    }


    [Fact]
    public async Task GenerateReportAsync_DebeLlamarGeneradorConEventosYTipoReporte()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Word,
            TipoReporte = TipoReporte.General
        };

        var eventos = new List<Evento>
        {
            new() { id_evento = 1, nombre_evento = "Evento 1" },
            new() { id_evento = 2, nombre_evento = "Evento 2" }
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(eventos);

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 28 });

        // Act
        await _service.GenerateReportAsync(request);

        // Assert
        _mockReportGenerator.Verify(gen => gen.GenerateAsync(
            It.Is<IEnumerable<Evento>>(e => e.Count() == 2),
            TipoReporte.General,
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }


    [Fact]
    public async Task GenerateReportAsync_DebePasarCancellationTokenAlGenerador()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        var cts = new CancellationTokenSource();
        var ct = cts.Token;

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            ct
        )).ReturnsAsync(new byte[] { 29 });

        // Act
        await _service.GenerateReportAsync(request, ct);

        // Assert
        _mockReportGenerator.Verify(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            ct
        ), Times.Once);
    }


    [Fact]
    public async Task GenerateReportAsync_ConEventosVacios_DebeGenerarReporteVacio()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Excel,
            TipoReporte = TipoReporte.Actividades
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 30 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);
        Assert.Single(result.content);

        _mockReportGenerator.Verify(gen => gen.GenerateAsync(
            It.Is<IEnumerable<Evento>>(e => !e.Any()),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task GenerateReportAsync_ConPeriodoNullYFechasNull_DebeUsarPeriodoPorDefecto()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = null,
            From = null,
            To = null,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        _mockEventoRepository.Setup(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            null, null,
            It.IsAny<int>(), It.IsAny<int>()
        )).ReturnsAsync(new List<Evento>());

        _mockReportGenerator.Setup(gen => gen.GenerateAsync(
            It.IsAny<IEnumerable<Evento>>(),
            It.IsAny<TipoReporte>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(new byte[] { 31 });

        // Act
        var result = await _service.GenerateReportAsync(request);

        // Assert
        Assert.NotNull(result.content);

        _mockEventoRepository.Verify(repo => repo.GetFiltered(
            It.IsAny<int?>(), It.IsAny<int[]?>(), It.IsAny<int?>(), It.IsAny<string?>(),
            null, null,
            It.IsAny<int>(), It.IsAny<int>()
        ), Times.Once);
    }
}