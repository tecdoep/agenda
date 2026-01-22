import { TIPOEVENTO, type Event } from "@/types/EventoModel";
import { EVENT_STATUS_COLORS } from "./eventConstants";

/**
 * Obtiene el color correspondiente a un estatus de evento
 */
export function getStatusColor(status: number): string {
  return (
    EVENT_STATUS_COLORS[status as keyof typeof EVENT_STATUS_COLORS] ||
    "bg-gray-500"
  );
}

/**
 * Filtra eventos por día
 */
export function filterEventsByDay(events: Event[], day: number): Event[] {
  return events.filter((event) => event.dia === day);
}

/**
 * Agrupa eventos por día
 */
export function groupEventsByDay(events: Event[]) {
  const today = filterEventsByDay(events, 0);
  const tomorrow = filterEventsByDay(events, 1);
  const dayAfterTomorrow = filterEventsByDay(events, 2);

  return {
    recentEvents: today,
    upcomingEvents: tomorrow,
    weekEvents: dayAfterTomorrow,
  };
}

/**
 * Calcula estadísticas de eventos
 */
export function calculateEventStats(events: Event[]) {
  const grouped = groupEventsByDay(events);

  return {
    total: events.length,
    recent: grouped.recentEvents.length,
    upcoming: grouped.upcomingEvents.length,
    twodays: grouped.weekEvents.length,
  };
}

/**
 * Formatea el ID del evento con padding
 */
export function formatEventId(id: number): string {
  return `#${id.toString().padStart(4, "0")}`;
}

/**
 * Verifica si todos los eventos de una lista están seleccionados
 */
export function areAllEventsSelected(
  events: Event[],
  selectedEvents: Set<number>
): boolean {
  if (events.length === 0) return false;
  return events.every((e) => selectedEvents.has(e.idEvento!));
}

/**
 * Obtiene los IDs de los eventos seleccionados
 */
export function getSelectedEventIds(selectedEvents: Set<number>): number[] {
  return Array.from(selectedEvents);
}

/**
 * Valida si un evento puede ser editado (no es compartido)
 */
export function canEditEvent(event: Event): boolean {
  return event.tipoEvento !== TIPOEVENTO.compartido; // TIPOEVENTO.compartido
}

/**
 * Valida si un evento puede cambiar de estatus (no es compartido)
 */
export function canChangeEventStatus(event: Event): boolean {
  return event.tipoEvento !== TIPOEVENTO.compartido; // TIPOEVENTO.compartido
}
