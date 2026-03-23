import { agendaApi } from "@/api/agenda.api";
import AuthContext from "@/context/AuthContext";
import { type Seguimiento } from "@/types/EventoModel";
import { useQuery } from "@tanstack/react-query";
import { useContext } from "react";
import { useParams } from "react-router-dom";

export function useSeguimiento() {
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;
  const { id } = useParams();

  const {
    data: seguimientoData,
    isLoading,
    refetch,
  } = useQuery<Seguimiento>({
    queryKey: ["seguimiento", id],
    queryFn: async () => {
      const response = await agendaApi.get(`/eventos/${id}/Seguimiento`);
      return response.data;
    },
    enabled: !!userId && !!id,
  });

  return {
    seguimientoData,
    isLoading,
    refetch,
    idEvento: id,
  };
}
