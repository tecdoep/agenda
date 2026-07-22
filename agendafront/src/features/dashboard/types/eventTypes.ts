export type FormatoReporte = "Word" | "Excel" | "PDF";
export type Dia = "Hoy" | "Mañana" | "Pasado Mañana";
import {
  type Event,
  type EventSeg,
  type EventSeguimiento,
} from "../../../types/EventoModel";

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

export interface EventSeguimientoDataSeg {
  asiganados: EventSeg[];
  proceso: EventSeg[];
  finalizados: EventSeg[];
}

export interface EventSeguimientoData {
  asiganados: EventSeguimiento[];
  proceso: EventSeguimiento[];
  finalizados: EventSeguimiento[];
}
