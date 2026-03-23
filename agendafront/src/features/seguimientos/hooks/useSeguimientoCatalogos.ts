import { agendaApi } from "@/api/agenda.api";
import type { TipoApoyo, TipoPersona } from "@/types/EventoModel";
import { useQuery } from "@tanstack/react-query";

export function useSeguimientoCatalogos() {
  const { data: tiposApoyo = [], isLoading: isLoadingApoyo } = useQuery<
    TipoApoyo[]
  >({
    queryKey: ["catalogo-tipo-apoyo"],
    queryFn: async () => {
      const response = await agendaApi.get("/TipoApoyo");
      return response.data;
    },
  });

  const { data: tiposPersona = [], isLoading: isLoadingPersona } = useQuery<
    TipoPersona[]
  >({
    queryKey: ["catalogo-tipo-persona"],
    queryFn: async () => {
      const response = await agendaApi.get("/TipoPersona");
      return response.data;
    },
  });

  return {
    tiposApoyo,
    tiposPersona,
    isLoadingApoyo,
    isLoadingPersona,
    isLoadingCatalogos: isLoadingApoyo || isLoadingPersona,
  };
}
