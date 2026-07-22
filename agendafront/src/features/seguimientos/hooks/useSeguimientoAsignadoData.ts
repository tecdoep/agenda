import { useQuery } from "@tanstack/react-query";
import { useContext, useMemo } from "react";

import { agendaApi } from "@/api/agenda.api";
import AuthContext from "@/context/AuthContext";
import {
  type EventSeguimiento,
  type SearchCriteria,
} from "@/types/EventoModel";
import type { EventSeguimientoData } from "../../dashboard/types/eventTypes";

export function useSeguimientoAsignadoData(
  searchCriteria: SearchCriteria,
  enabled: boolean = false,
) {
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;

  const {
    data: eventosSeguimientos,
    isLoading,
    refetch,
  } = useQuery<EventSeguimiento[]>({
    queryKey: ["seguimientos-asignados", userId],
    queryFn: async () => {
      const response = await agendaApi.post(
        "/Seguimientos/asignados",
        searchCriteria,
      );
      return response.data;
    },
    enabled: !!userId && enabled,
  });

  const eventData = useMemo<EventSeguimientoData>(() => {
    if (!eventosSeguimientos) {
      return {
        asiganados: [],
        proceso: [],
        finalizados: [],
      };
    }

    const asiganados = eventosSeguimientos.filter(
      (e) => e.idEstatusSeguimiento === 1,
    );
    const proceso = eventosSeguimientos.filter(
      (e) => e.idEstatusSeguimiento === 2,
    );
    const finalizados = eventosSeguimientos.filter(
      (e) => e.idEstatusSeguimiento === 3,
    );

    return {
      asiganados,
      proceso,
      finalizados,
    };
  }, [eventosSeguimientos]);

  return {
    ...eventData,
    isLoading,
    refetch,
  };
}
