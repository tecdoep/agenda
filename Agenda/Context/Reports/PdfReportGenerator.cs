using Agenda.Context.Reports.Pdf;
using Agenda.Enums;
using Agenda.Interfaces.Reports;
using Agenda.Models;

namespace Agenda.Context.Reports;

public class PdfReportGenerator : IReportGenerator
{
    private readonly PdfTableBuilder _tableBuilder = new();

    public ReportFormat Format => ReportFormat.Pdf;

    public async Task<byte[]> GenerateAsync(IEnumerable<Evento> eventos, TipoReporte tipoReporte, CancellationToken ct = default)
    {

        using var memoryStream = new MemoryStream();
        _tableBuilder.CreateEventsTable(memoryStream, eventos, tipoReporte);
        return memoryStream.ToArray();
    }
}
