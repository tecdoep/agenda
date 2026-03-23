import { agendaApi } from "@/api/agenda.api";
import AuthContext from "@/context/AuthContext";
import { type Seguimiento } from "@/types/EventoModel";
import { useQuery } from "@tanstack/react-query";
import { useContext } from "react";

export function useSeguimiento() {
  const { claims } = useContext(AuthContext);
  const id = claims?.find((c) => c.key === "id")?.value;

  const {
    data: seguimientoData,
    isLoading,
    refetch,
  } = useQuery<Seguimiento>({
    queryKey: ["apoyos", id],
    queryFn: async () => {
      const response = await agendaApi.get(`/eventos/${id}/Seguimiento`);
      return response.data;
    },    
  });

  return {
    seguimientoData,
    isLoading,
    refetch,
    idEvento: id,
  };
}
