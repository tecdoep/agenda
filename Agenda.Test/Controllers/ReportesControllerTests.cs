using Agenda.Controllers;
using Agenda.Core.Dtos;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Agenda.Test.Controllers;

public class ReportesControllerTests
{
    private readonly Mock<IReportService> _mockReportService;
    private readonly ReportesController _controller;
    private const string TestUserId = "user123";

    public ReportesControllerTests()
    {
        _mockReportService = new Mock<IReportService>();
        _controller = new ReportesController(_mockReportService.Object);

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

    [Fact]
    public async Task Generar_ConFormatoPdf_DebeRetornarArchivoConContentTypeCorrecto()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        var pdfContent = new byte[] { 0x25, 0x50, 0x44, 0x46 }; // %PDF
        var contentType = "application/pdf";
        var fileName = "reporte.pdf";

        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((pdfContent, contentType, fileName));

        // Act
        var result = await _controller.Generar(request, CancellationToken.None);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal(contentType, fileResult.ContentType);
        Assert.Equal(fileName, fileResult.FileDownloadName);
        Assert.Equal(pdfContent, fileResult.FileContents);
        Assert.False(fileResult.EnableRangeProcessing);

        _mockReportService.Verify(
            s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Generar_ConFormatoWord_DebeRetornarArchivoConContentTypeCorrecto()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Week,
            Format = ReportFormat.Word,
            TipoReporte = TipoReporte.General
        };

        var wordContent = new byte[] { 0x50, 0x4B, 0x03, 0x04 }; // PK (ZIP signature)
        var contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        var fileName = "reporte.docx";

        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((wordContent, contentType, fileName));

        // Act
        var result = await _controller.Generar(request, CancellationToken.None);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal(contentType, fileResult.ContentType);
        Assert.Equal(fileName, fileResult.FileDownloadName);
        Assert.Equal(wordContent, fileResult.FileContents);
    }

    [Fact]
    public async Task Generar_ConFormatoExcel_DebeRetornarArchivoConContentTypeCorrecto()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Month,
            Format = ReportFormat.Excel,
            TipoReporte = TipoReporte.Agenda
        };

        var excelContent = new byte[] { 0x50, 0x4B, 0x03, 0x04 };
        var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        var fileName = "reporte.xlsx";

        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((excelContent, contentType, fileName));

        // Act
        var result = await _controller.Generar(request, CancellationToken.None);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal(contentType, fileResult.ContentType);
        Assert.Equal(fileName, fileResult.FileDownloadName);
    }

    [Fact]
    public async Task Generar_SinUsuarioAutenticado_DebeUsarUsuarioDefault()
    {
        // Arrange
        _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal();

        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.General
        };

        var content = new byte[] { 1, 2, 3 };
        _mockReportService
            .Setup(s => s.GenerateReportAsync("0", request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((content, "application/pdf", "report.pdf"));

        // Act
        await _controller.Generar(request, CancellationToken.None);

        // Assert
        _mockReportService.Verify(
            s => s.GenerateReportAsync("0", request, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Generar_ConCancellationToken_DebePasarloAlServicio()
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

        var content = new byte[] { 1, 2, 3 };
        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, ct))
            .ReturnsAsync((content, "application/pdf", "report.pdf"));

        // Act
        await _controller.Generar(request, ct);

        // Assert
        _mockReportService.Verify(
            s => s.GenerateReportAsync(TestUserId, request, ct),
            Times.Once
        );
    }

    [Fact]
    public async Task Generar_DebeEstablecerContentDispositionHeader()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        var fileName = "reporte_actividades_20250115.pdf";
        var content = new byte[] { 1, 2, 3 };

        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((content, "application/pdf", fileName));

        // Act
        await _controller.Generar(request, CancellationToken.None);

        // Assert
        var expectedHeader = $"attachment; filename=\"{fileName}\"";
        Assert.Equal(expectedHeader, _controller.Response.Headers.ContentDisposition.ToString());
    }

    [Fact]
    public async Task Generar_ConReporteVacio_DebeRetornarArchivoVacio()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        var emptyContent = Array.Empty<byte>();
        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync((emptyContent, "application/pdf", "reporte_vacio.pdf"));

        // Act
        var result = await _controller.Generar(request, CancellationToken.None);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Empty(fileResult.FileContents);
    }

    [Fact]
    public async Task Generar_ConExcepcion_DebePropagularExcepcion()
    {
        // Arrange
        var request = new ReportRequest
        {
            Period = ReportPeriod.Today,
            Format = ReportFormat.Pdf,
            TipoReporte = TipoReporte.Actividades
        };

        _mockReportService
            .Setup(s => s.GenerateReportAsync(TestUserId, request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Error al generar reporte"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(
            () => _controller.Generar(request, CancellationToken.None)
        );
    }
}
