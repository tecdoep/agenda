export type FormatoReporte = "Word" | "Excel" | "PDF";
export type Dia = "Hoy" | "Mañana" | "Pasado Mañana";
import { type Event } from "../../../types/EventoModel";

export interface EventStats {
  total: number;
  recent: number;
  upcoming: number;
  twodays: number;
}

export interface EventData {
  recentEvents: Event[];
  upcomingEvents: Event[];
  weekEvents: Event[];
  stats: EventStats;
}

export interface EventSeguimientoData {
  asiganados: Event[];
  proceso: Event[];
  finalizados: Event[];
}
