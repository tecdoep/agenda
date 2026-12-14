import { agendaApi } from "@/api/agenda.api";
import { type Rol } from "@/types/EventoModel";
import { useQuery } from "@tanstack/react-query";

export function useRoles() {
  const {
    data: rolData,
    isLoading,
    refetch,
  } = useQuery<Rol[]>({
    queryKey: ["roles"],
    queryFn: async () => {
      const response = await agendaApi.get(`/rol`);
      return response.data;
    },
  });

  return {
    rolData,
    isLoading,
    refetch,
  };
}
