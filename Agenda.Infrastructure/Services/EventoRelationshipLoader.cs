using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Services;

public class EventoRelationshipLoader(
    IDbRepositoryManager repositoryManager,
    ILogger<EventoRelationshipLoader> logger) : IEventoRelationshipLoader
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<EventoRelationshipLoader> _logger = logger;

    public async Task LoadRelationshipsAsync(Evento evento)
    {
        var funcionarioTask = _repositoryManager.FuncionarioRepository.GetById(evento.funcionario_id);
        var funcionarioSeguimientoTask = _repositoryManager.FuncionarioRepository.GetById(evento.idFunSeguimiento ?? 0);
        var estadoTask = _repositoryManager.EstadoRepository.GetById(evento.idEstado);
        var municipioTask = _repositoryManager.MunicipioRepository.GetById(evento.idMpio);
        var eventosGestionTask = _repositoryManager.EventoGestionRepository.GetGestionByEvent(evento.id_evento);
        var estatusTask = _repositoryManager.EstatusRepository.GetById(evento.idEstatus);

        await Task.WhenAll(
            funcionarioTask,
            funcionarioSeguimientoTask,
            estadoTask,
            municipioTask,
            eventosGestionTask,
            estatusTask);

        evento.Funcionario = await funcionarioTask;
        evento.FuncionarioSeguimiento = await funcionarioSeguimientoTask;
        evento.Estado = await estadoTask;
        evento.Municipio = await municipioTask;
        evento.EventosGestion = await eventosGestionTask;
        evento.Estatus = await estatusTask;
    }

    public async Task<List<Evento>> LoadRelationshipsBatchAsync(List<Evento> eventos)
    {
        if (eventos.Count == 0) return eventos;

        var funcionariosIds = eventos.Select(e => e.funcionario_id).Distinct().ToList();
        var estadosIds = eventos.Select(e => e.idEstado).Distinct().ToList();
        var municipiosIds = eventos.Select(e => e.idMpio).Distinct().ToList();
        var eventosIds = eventos.Select(e => e.id_evento).ToList();
        var estatusIds = eventos.Select(e => e.idEstatus).Distinct().ToList();
        var funcionariosSeguimientoIds = eventos.Where(e => e.idFunSeguimiento.HasValue).Select(e => e.idFunSeguimiento!.Value).Distinct().ToList();

        var funcionariosTask = LoadFuncionarios(funcionariosIds);
        var estadosTask = LoadEstados(estadosIds);
        var municipiosTask = LoadMunicipios(municipiosIds, estadosIds);
        var eventosGestionTask = CargarEventosGestionBatch(eventosIds);
        var estatusTask = LoadEstatus(estatusIds);
        var funcionariosCompartidosTask = CargarFuncionariosCompartidosBatch(eventosIds);
        var funcionariosSeguimientoTask = LoadFuncionarios(funcionariosSeguimientoIds);


        await Task.WhenAll(
            funcionariosTask,
            estadosTask,
            municipiosTask,
            eventosGestionTask,
            estatusTask,
            funcionariosCompartidosTask,
            funcionariosSeguimientoTask
        );

        var funcionarios = await funcionariosTask;
        var estados = await estadosTask;
        var municipios = await municipiosTask;
        var eventosGestion = await eventosGestionTask;
        var estatus = await estatusTask;
        var funcionariosCompartidos = await funcionariosCompartidosTask;
        var funcionariosSeguimiento = await funcionariosSeguimientoTask;

        var funcionariosDict = funcionarios.ToDictionary(f => f.IdFuncionario);
        var estadosDict = estados.ToDictionary(e => e.idEstado);
        var municipiosDict = municipios.ToDictionary(m => m.idMpio);
        var estatusDict = estatus.ToDictionary(e => e.Id);
        var eventosGestionDict = eventosGestion
            .GroupBy(eg => eg.EventoId)
            .ToDictionary(g => g.Key, g => g.ToList());
        var funcionariosCompartidosDict = funcionariosCompartidos
            .GroupBy(fc => fc.IdEvento)
            .ToDictionary(g => g.Key, g => g.ToList());
        var funcionariosSeguimientoDict = funcionariosSeguimiento.ToDictionary(f => f.IdFuncionario);

        foreach (var evento in eventos)
        {
            evento.Funcionario = funcionariosDict.GetValueOrDefault(evento.funcionario_id);
            evento.Estado = estadosDict.GetValueOrDefault(evento.idEstado);
            evento.Municipio = municipiosDict.GetValueOrDefault(evento.idMpio);
            evento.Estatus = estatusDict.GetValueOrDefault(evento.idEstatus);
            evento.EventosGestion = eventosGestionDict.GetValueOrDefault(evento.id_evento, []);
            evento.EventoFuncionarios = funcionariosCompartidosDict.GetValueOrDefault(evento.id_evento, []);
            evento.FuncionarioSeguimiento = evento.idFunSeguimiento.HasValue
                ? funcionariosSeguimientoDict.GetValueOrDefault(evento.idFunSeguimiento.Value)
                : null;
        }

        return eventos;
    }

    public async Task<Estatus?> LoadEstatusSeguimientoAsync(int eventoId)
    {
        return await _repositoryManager.SeguimientoRepository.GetEstatusSegumientoByIdEvento(eventoId);
    }

    private async Task<List<Funcionario>> LoadFuncionarios(List<int> ids)
    {
        if (ids.Count == 0) return [];
        var funcionarios = await _repositoryManager.FuncionarioRepository.GetByIdsAsync(ids);
        return [.. funcionarios];
    }

    private async Task<List<Estado>> LoadEstados(List<int> ids)
    {
        if (ids.Count == 0) return [];
        var estados = await _repositoryManager.EstadoRepository.GetByIdsAsync(ids);
        return [.. estados];
    }

    private async Task<List<Municipio>> LoadMunicipios(List<int> ids, List<int> idsEstado)
    {
        if (ids.Count == 0) return [];
        var municipios = await _repositoryManager.MunicipioRepository.GetByIdsAsync(ids);
        return [.. municipios];
    }

    private async Task<List<Estatus>> LoadEstatus(List<int> ids)
    {
        if (ids.Count == 0) return [];
        var estatus = await _repositoryManager.EstatusRepository.GetByIdsAsync(ids);
        return [.. estatus];
    }

    private async Task<List<EventoGestion>> CargarEventosGestionBatch(List<int> eventosIds)
    {
        if (eventosIds.Count == 0) return [];
        return await _repositoryManager.EventoGestionRepository.GetGestionByEventsAsync(eventosIds);
    }
    private async Task<List<EventoFuncionario>> CargarFuncionariosCompartidosBatch(List<int> eventosIds)
    {
        if (eventosIds.Count == 0) return [];
        return await _repositoryManager.EventoSharedRepository.GetFuncionariosByIdsAsync(eventosIds);
    }
}
