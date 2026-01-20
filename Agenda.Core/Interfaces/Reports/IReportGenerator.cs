using Agenda.Core.Enums;
using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Reports;

public interface IReportGenerator
{
    // recibe datos ya preparados y genera bytes del documento
    Task<byte[]> GenerateAsync(IEnumerable<Evento> eventos, TipoReporte tipoReporte, CancellationToken ct = default);
    ReportFormat Format { get; }
}

