using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Enums;
using Agenda.Core.Extensions;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Interfaces.Repository;

namespace Agenda.Infrastructure.Services;

public class ReportService(IReportGeneratorFactory factory, IDbRepositoryManager repositoryManager) : IReportService
{
    private readonly IReportGeneratorFactory _factory = factory;
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;

    public async Task<(byte[] content, string contentType, string fileName)> GenerateReportAsync(
        string userId,
        ReportRequest req,
        CancellationToken ct = default
    )
    {
        DateTime? from = req.From;
        DateTime? to = req.To;
        if (!from.HasValue && !to.HasValue)
        {
            var today = DateTime.Today;
            switch (req.Period)
            {
                case ReportPeriod.Today:
                    from = today;
                    to = today;
                    break;
                case ReportPeriod.Tomorrow:
                    from = today.AddDays(1);
                    to = today.AddDays(1);
                    break;
                case ReportPeriod.TwoDays:
                    from = today.AddDays(2);
                    to = today.AddDays(2);
                    break;
                case ReportPeriod.Week:
                    var diff = (int)today.DayOfWeek;
                    var startOfWeek = today.AddDays(-diff);
                    from = startOfWeek;
                    to = startOfWeek.AddDays(6);
                    break;
                case ReportPeriod.Month:
                    from = new DateTime(today.Year, today.Month, 1);
                    to = from.Value.AddMonths(1).AddDays(-1);
                    break;
            }
        }

        var eventos = await _repositoryManager.EventoRepository.GetFiltered(userId, req.IdEstado, req.IdMpio, req.IdLocalidad, req.Search, from, to, req.Page, req.PageSize);

        foreach (var evento in eventos)
        {
            var funcionario = _repositoryManager.FuncionarioRepository.GetById(evento.funcionario_id);
            var estado = _repositoryManager.EstadoRepository.GetById(evento.idEstado);
            var municipio = _repositoryManager.MunicipioRepository.GetById(evento.idMpio);
            var eventosGestion = _repositoryManager.EventoGestionRepository.GetGestionByEvent(evento.id_evento);

            await Task.WhenAll(funcionario, estado, municipio, eventosGestion);

            evento.Estado = await estado;
            evento.Municipio = await municipio;
            evento.Funcionario = await funcionario;
            evento.EventosGestion = await eventosGestion;
        }

        var generator = _factory.GetGenerator(req.Format);

        var bytes = await generator.GenerateAsync(eventos, req.TipoReporte, ct);

        var (contentType, ext) = req.Format switch
        {
            ReportFormat.Word => ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "docx"),
            ReportFormat.Excel => ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
            ReportFormat.Pdf => ("application/pdf", "pdf"),
            _ => ("application/octet-stream", "bin")
        };

        var fileName = $"report_{req.Format.ToString().ToLower()}_{DateTime.UtcNow:yyyyMMddHHmm}.{ext}";
        return (bytes, contentType, fileName);
    }

    public async Task<(byte[] content, string contentType, string fileName)> GenerateReportByEventoIdAsync(
        EventoConSeguimientosDto seguimientoDto,
        ReportFormat format,
        CancellationToken ct = default
    )
    {
        var generator = _factory.GetGenerator(format);
        var bytes = await generator.GenerateReportByEventoIdAsync(seguimientoDto, ct);
        var (contentType, ext) = format switch
        {
            ReportFormat.Word => ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "docx"),
            ReportFormat.Excel => ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
            ReportFormat.Pdf => ("application/pdf", "pdf"),
            _ => ("application/octet-stream", "bin")
        };

        var fileName = $"report_{format.ToString().ToLower()}_{DateTime.UtcNow:yyyyMMddHHmm}.{ext}";
        return (bytes, contentType, fileName);
    }

    public async Task<(byte[] content, string contentType, string fileName)> GenerateReportSeguimientosAsync(
         string userId,
        ReportSeguimientoRequest req,
        ReportFormat format,
        CancellationToken ct = default
    )
    {
        var eventos = await _repositoryManager.EventoRepository.GetFiltered(userId, req.IdEstado, req.IdsMunicipios, null, req.Search, req.Finicio, req.Ffin, null, null, true, req.IdsEstatusSeguimientos, req.Funcionario);
        var listEventosConSeguimiento = new List<EventoConSeguimientosDto>();

        foreach (var evento in eventos)
        {
            var funcionario = _repositoryManager.FuncionarioRepository.GetById(evento.funcionario_id);
            var estado = _repositoryManager.EstadoRepository.GetById(evento.idEstado);
            var municipio = _repositoryManager.MunicipioRepository.GetById(evento.idMpio);
            var funcionarioSeguimiento = _repositoryManager.FuncionarioRepository.GetById(evento.idFunSeguimiento ?? 0);

            await Task.WhenAll(funcionario, estado, municipio, funcionarioSeguimiento);

            evento.Estado = await estado;
            evento.Municipio = await municipio;
            evento.Funcionario = await funcionario;
            evento.FuncionarioSeguimiento = await funcionarioSeguimiento;
            var seguimiento = await _repositoryManager.SeguimientoRepository.GetByEventoId(evento.id_evento);

            if (seguimiento != null)
            {
                var tiposApoyoTask = _repositoryManager.SeguimientoRepository.GetTiposApoyoBySeguimientoId(seguimiento.Id);
                var tiposPersonaTask = _repositoryManager.SeguimientoRepository.GetTiposPersonaBySeguimientoId(seguimiento.Id);
                var tipoEstatusTask = _repositoryManager.EstatusRepository.GetById(seguimiento.Estatus_id);

                await Task.WhenAll(tiposApoyoTask, tiposPersonaTask, tipoEstatusTask);

                seguimiento.SeguimientosTiposApoyo = await tiposApoyoTask;
                seguimiento.SeguimientosTiposPersona = await tiposPersonaTask;
                seguimiento.Estatus = await tipoEstatusTask;
            }
            var eventoResponse = evento.ToResponseDto();
            var eventoConSeguimiento = eventoResponse.ToEventoConSeguimientosDto(seguimiento);
            listEventosConSeguimiento.Add(eventoConSeguimiento);

        }
        var generator = _factory.GetGenerator(format);

        var bytes = await generator.GenerateConcentratedSeguimientoReport([.. listEventosConSeguimiento], ct);

        var (contentType, ext) = format switch
        {
            ReportFormat.Word => ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "docx"),
            ReportFormat.Excel => ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
            ReportFormat.Pdf => ("application/pdf", "pdf"),
            _ => ("application/octet-stream", "bin")
        };

        var fileName = $"report_{format.ToString().ToLower()}_{DateTime.UtcNow:yyyyMMddHHmm}.{ext}";
        return (bytes, contentType, fileName);
    }

}