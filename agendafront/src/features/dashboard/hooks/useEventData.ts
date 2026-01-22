import { useQuery } from "@tanstack/react-query";
import { useContext, useMemo } from "react";

import { agendaApi } from "@/api/agenda.api";
import AuthContext from "@/context/AuthContext";
import { type Event } from "@/types/EventoModel";
import type { EventData } from "../types/eventTypes";
import { calculateEventStats, groupEventsByDay } from "../utils/eventUtils";

export function useEventData() {
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;

  const {
    data: eventos,
    isLoading,
    refetch,
  } = useQuery<Event[]>({
    queryKey: ["eventosproximos", userId],
    queryFn: async () => {
      const response = await agendaApi.get("/Eventos/TodayAndTwoDays");
      return response.data;
    },
    enabled: !!userId,
  });

  const eventData = useMemo<EventData>(() => {
    if (!eventos) {
      return {
        recentEvents: [],
        upcomingEvents: [],
        weekEvents: [],
        stats: { total: 0, recent: 0, upcoming: 0, twodays: 0 },
      };
    }

    const grouped = groupEventsByDay(eventos);
    const stats = calculateEventStats(eventos);

    return {
      ...grouped,
      stats,
    };
  }, [eventos]);

  return {
    ...eventData,
    isLoading,
    refetch,
  };
}
