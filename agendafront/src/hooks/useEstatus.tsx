import { agendaApi } from "@/api/agenda.api";
import { useQuery } from "@tanstack/react-query";

export interface Estatus {
  id: number;
  nombre: string;
}
export const useEstatus = () => {
  return useQuery<Estatus[]>({
    queryKey: ["estatus"],
    queryFn: async () => (await agendaApi.get(`/Estatus`)).data,
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};
