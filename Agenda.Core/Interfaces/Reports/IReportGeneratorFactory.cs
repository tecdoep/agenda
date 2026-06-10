using Agenda.Core.Enums;

namespace Agenda.Core.Interfaces.Reports;

public interface IReportGeneratorFactory
{
    IReportGenerator GetGenerator(ReportFormat format);

}