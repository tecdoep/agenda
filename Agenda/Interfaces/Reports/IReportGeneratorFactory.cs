using Agenda.Enums;

namespace Agenda.Interfaces.Reports;

public interface IReportGeneratorFactory
{
    IReportGenerator GetGenerator(ReportFormat format);
}