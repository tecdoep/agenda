import { useQuery } from "@tanstack/react-query";
import { useContext, useMemo } from "react";

import { agendaApi } from "@/api/agenda.api";
import AuthContext from "@/context/AuthContext";
import { type EventSeguimiento } from "@/types/EventoModel";
import type { EventSeguimientoData } from "../../dashboard/types/eventTypes";

export function useSeguimientoAsignadoData() {
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;

  const {
    data: eventosSeguimientos,
    isLoading,
    refetch,
  } = useQuery<EventSeguimiento[]>({
    queryKey: ["seguimientos", userId],
    queryFn: async () => {
      const response = await agendaApi.get("/Seguimientos");
      return response.data;
    },
    enabled: !!userId,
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
