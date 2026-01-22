export const EVENT_STATUS = {
  PENDIENTE: 1,
  EN_PROCESO: 2,
  COMPLETADO: 3,
} as const;

export const EVENT_STATUS_COLORS = {
  [EVENT_STATUS.PENDIENTE]: "bg-yellow-500",
  [EVENT_STATUS.EN_PROCESO]: "bg-blue-500",
  [EVENT_STATUS.COMPLETADO]: "bg-green-500",
} as const;

export const EVENT_STATUS_LABELS = {
  [EVENT_STATUS.PENDIENTE]: "Pendiente",
  [EVENT_STATUS.EN_PROCESO]: "En Proceso",
  [EVENT_STATUS.COMPLETADO]: "Completado",
} as const;

export const DAY_FILTERS = {
  HOY: 0,
  MANANA: 1,
  PASADO_MANANA: 2,
} as const;

export const STATS_CONFIG = [
  {
    title: "Eventos de Hoy",
    key: "recent" as const,
    borderColor: "border-t-4 border-t-accent",
    iconColor: "text-accent",
    dia: DAY_FILTERS.HOY,
  },
  {
    title: "Eventos de Mañana",
    key: "upcoming" as const,
    borderColor: "border-t-4 border-t-primary",
    iconColor: "text-primary",
    dia: DAY_FILTERS.MANANA,
  },
  {
    title: "Eventos en 2 Días",
    key: "twodays" as const,
    borderColor: "border-t-4 border-t-blue-500",
    iconColor: "text-blue-500",
    dia: DAY_FILTERS.PASADO_MANANA,
  },
] as const;

export const EVENT_SECTIONS_CONFIG = [
  {
    title: "Eventos de Hoy",
    eventsKey: "recentEvents" as const,
    statsKey: "recent" as const,
    borderColor: "border-l-4 border-l-accent",
    dia: "Hoy" as const,
  },
  {
    title: "Eventos de Mañana",
    eventsKey: "upcomingEvents" as const,
    statsKey: "upcoming" as const,
    borderColor: "border-l-4 border-l-primary",
    dia: "Mañana" as const,
  },
  {
    title: "Eventos en 2 Días",
    eventsKey: "weekEvents" as const,
    statsKey: "twodays" as const,
    borderColor: "border-l-4 border-l-blue-500",
    dia: "En Dos Días" as const,
  },
] as const;
