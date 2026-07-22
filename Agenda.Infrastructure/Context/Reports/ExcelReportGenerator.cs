using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Models;
using Agenda.Infrastructure.Context.Reports.Agenda.Excel;
using Agenda.Infrastructure.Context.Reports.Seguimiento.Excel;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Hosting;


namespace Agenda.Infrastructure.Context.Reports;

public class ExcelReportGenerator(IWebHostEnvironment env) : IReportGenerator
{
    private readonly IWebHostEnvironment _env = env;
    private readonly ExcelTableBuilder _tableBuilder = new();
    private readonly ConcentradoSeguimientosExcel _concentradoSeguimiento = new();
    public ReportFormat Format => ReportFormat.Excel;

    public async Task<byte[]> GenerateAsync(IEnumerable<Evento> eventos, TipoReporte tipoReporte, CancellationToken ct = default)
    {
        var templateFileName = GetTemplateFileName(tipoReporte);
        var templatePath = Path.Combine(_env.ContentRootPath, "Files", templateFileName);

        if (!File.Exists(templatePath))
            throw new FileNotFoundException($"Template not found: {templatePath}");

        var outputPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xlsx");

        File.Copy(templatePath, outputPath, true);

        try
        {
            using (var workbook = new XLWorkbook(outputPath))
            {
                var worksheet = workbook.Worksheets.FirstOrDefault()
                    ?? throw new InvalidOperationException("El template no contiene hojas de trabajo");

                _tableBuilder.CreateEventsTable(worksheet, eventos, tipoReporte);

                workbook.Save();
            }

            return await File.ReadAllBytesAsync(outputPath, ct);
        }
        finally
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);
        }
    }

    private static string GetTemplateFileName(TipoReporte tipoReporte)
    {
        return tipoReporte switch
        {
            TipoReporte.Actividades => "plantilla_excel.xlsx",
            TipoReporte.General => "plantilla_excel_sin_acuerdos.xlsx",
            TipoReporte.Agenda => "plantilla_excel_agenda.xlsx",
            _ => throw new ArgumentException($"Tipo de reporte no soportado: {tipoReporte}")
        };
    }

    public Task<byte[]> GenerateReportByEventoIdAsync(EventoConSeguimientosDto seguimientoDto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task<byte[]> GenerateConcentratedSeguimientoReport(EventoConSeguimientosDto[] eventosConSeguimiento, CancellationToken ct = default)
    {
        var folderPath = Path.Combine(_env.ContentRootPath, "Files");
        
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var outputPath = Path.Combine(folderPath, $"{Guid.NewGuid()}.xlsx");

        try
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.AddWorksheet("Eventos");

                _concentradoSeguimiento.CreateEventsTable(worksheet, eventosConSeguimiento);

                workbook.SaveAs(outputPath);
            }

            return await File.ReadAllBytesAsync(outputPath, ct);
        }
        finally
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);
        }
    }
}
