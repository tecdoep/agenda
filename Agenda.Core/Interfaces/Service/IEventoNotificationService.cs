using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

/// <summary>
/// Servicio para gestionar notificaciones de eventos
/// </summary>
public interface IEventoNotificationService
{
    Task NotificarEventoCreado(int eventoId, Evento evento);
    Task NotificarEventoActualizado(int eventoId, Evento evento);
    Task NotificarEventoCancelado(int eventoId, Evento evento);
    Task NotificarSeguimientoEvento(int eventoId, Evento evento);
}
