using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Infrastructure.Context.Reports.Agenda.Word;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Hosting;

namespace Agenda.Infrastructure.Context.Reports;

public class WordReportGenerator(IWebHostEnvironment env) : IReportGenerator
{
    private readonly IWebHostEnvironment _env = env;
    private readonly WordDocumentConfigurator _documentConfigurator = new();
    private readonly WordTableBuilder _tableBuilder = new();
    public ReportFormat Format => ReportFormat.Word;

    public async Task<byte[]> GenerateAsync(IEnumerable<Evento> eventos, TipoReporte tipoReporte, CancellationToken ct = default)
    {
        var templatePath = Path.Combine(_env.ContentRootPath, "Files", "plantilla.docx");
        if (!File.Exists(templatePath))
            throw new FileNotFoundException($"Template not found: {templatePath}");

        var outputPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.docx");

        File.Copy(templatePath, outputPath, true);

        try
        {
            using (var doc = WordprocessingDocument.Open(outputPath, true))
            {
                var body = GetOrCreateDocumentBody(doc);

                WordDocumentConfigurator.SetPageMargins(body);
                WordDocumentConfigurator.AddTitle(body, tipoReporte.GetDescription());

                var table = _tableBuilder.CreateEventsTable(eventos, tipoReporte);
                body.AppendChild(table);

                doc.MainDocumentPart!.Document.Save();
            }

            return await File.ReadAllBytesAsync(outputPath, ct);
        }
        finally
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);
        }
    }

    private static Body GetOrCreateDocumentBody(WordprocessingDocument doc)
    {
        var mainPart = doc.MainDocumentPart;

        if (mainPart == null)
        {
            mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            mainPart.Document.AppendChild(new Body());
        }

        return mainPart.Document.Body!;
    }

    public Task<byte[]> GenerateReportByEventoIdAsync(EventoConSeguimientosDto seguimientoDto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<byte[]> GenerateConcentratedSeguimientoReport(EventoConSeguimientosDto[] seguimientoDto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}