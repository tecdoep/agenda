using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Infrastructure.Context.Reports.Agenda.Pdf;
using Agenda.Infrastructure.Context.Reports.Seguimiento.Pdf;
using Microsoft.Extensions.Configuration;

namespace Agenda.Infrastructure.Context.Reports;

public class PdfReportGenerator(IConfiguration configuration) : IReportGenerator
{
    public ReportFormat Format => ReportFormat.Pdf;
    public readonly IConfiguration _configuration = configuration;

    public async Task<byte[]> GenerateAsync(IEnumerable<Evento> eventos, TipoReporte tipoReporte, CancellationToken ct = default)
    {
        using var memoryStream = new MemoryStream();
        PdfTableBuilder.CreateEventsTable(memoryStream, eventos, tipoReporte);
        return memoryStream.ToArray();
    }

    public async Task<byte[]> GenerateReportByEventoIdAsync(EventoConSeguimientosDto seguimientoDto, CancellationToken ct = default)
    {
        using var memoryStream = new MemoryStream();
        var pdfBuilder = new SeguimientoPdfBuilder(_configuration);
        pdfBuilder.CreateSeguimientoReport(memoryStream, seguimientoDto);
        return memoryStream.ToArray();
    }

    public Task<byte[]> GenerateConcentratedSeguimientoReport(EventoConSeguimientosDto[] seguimientoDto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
