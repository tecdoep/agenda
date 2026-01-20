using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Infrastructure.Context.Reports.Pdf;

namespace Agenda.Infrastructure.Context.Reports;

public class PdfReportGenerator : IReportGenerator
{
    private readonly PdfTableBuilder _tableBuilder = new();

    public ReportFormat Format => ReportFormat.Pdf;

    public async Task<byte[]> GenerateAsync(IEnumerable<Evento> eventos, TipoReporte tipoReporte, CancellationToken ct = default)
    {

        using var memoryStream = new MemoryStream();
        PdfTableBuilder.CreateEventsTable(memoryStream, eventos, tipoReporte);
        return memoryStream.ToArray();
    }
}
