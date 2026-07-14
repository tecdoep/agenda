using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Services;

public class EventoGestionManager(
    IDbRepositoryManager repositoryManager,
    ILogger<EventoGestionManager> logger) : IEventoGestionManager
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<EventoGestionManager> _logger = logger;

    public async Task ActualizarFuncionariosGestionAsync(Evento evento, List<int> nuevosFuncionariosIds)
    {
        var funcionariosActuales = await _repositoryManager.EventoGestionRepository.GetFuncionariosByEvent(evento.id_evento);

        var funcionariosActualesIds = funcionariosActuales
            .Select(uf => uf.FuncionarioId)
            .OrderBy(id => id)
            .ToList();

        var agendaIds = funcionariosActuales
            .Select(uf => uf.AgendaId)
            .ToList();

        var ordenadosNuevos = nuevosFuncionariosIds.OrderBy(id => id).ToList();

        if (!funcionariosActualesIds.SequenceEqual(ordenadosNuevos))
        {
            _logger.LogDebug(
                "Actualizando funcionarios de gestión para evento {EventoId}: {OldCount} -> {NewCount}",
                evento.id_evento, funcionariosActualesIds.Count, ordenadosNuevos.Count);

            await _repositoryManager.EventoGestionRepository.DeleteAgendaGestion(agendaIds);
            await _repositoryManager.EventoGestionRepository.DeleteFuncionariosByEvent(evento.id_evento);

            if (ordenadosNuevos.Count != 0)
            {
                var agendaIdsNew = await _repositoryManager.EventoGestionRepository.SetAgendaGestion(evento);
                await _repositoryManager.EventoGestionRepository.SetFuncionariosGestion(
                    evento.id_evento,
                    ordenadosNuevos,
                    agendaIdsNew);
            }
        }
    }

    public async Task<IEnumerable<FuncionarioGestion>> ObtenerFuncionariosGestionAsync()
    {
        return await _repositoryManager.FuncionariosGestionRepository.FuncionariosGestion();
    }
}
