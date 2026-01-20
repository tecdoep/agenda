using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Microsoft.Extensions.DependencyInjection;

namespace Agenda.Infrastructure.Context.Reports;

public class ReportGeneratorFactory(IServiceProvider provider) : IReportGeneratorFactory
{
    private readonly IServiceProvider _provider = provider;

    public IReportGenerator GetGenerator(ReportFormat format)
    {
        return format switch
        {
            ReportFormat.Word => _provider.GetRequiredService<WordReportGenerator>(),
            ReportFormat.Excel => _provider.GetRequiredService<ExcelReportGenerator>(),
            ReportFormat.Pdf => _provider.GetRequiredService<PdfReportGenerator>(),
            _ => throw new ArgumentOutOfRangeException(nameof(format))
        };
    }
}
