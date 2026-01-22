import { agendaApi } from "@/api/agenda.api";
import AuthContext from "@/context/AuthContext";
import { useQuery } from "@tanstack/react-query";
import { useContext } from "react";
export interface Estado {
  idEstado: number;
  estado: string;
}

export interface Municipio {
  idMpio: number;
  municipio: string;
  idEstado: number;
}

export interface Funcionario {
  idFun: number;
  idOrgano: number;
  funcionario?: string;
  cargo?: string;
}

export interface Funcionario2 {
  idFuncionario: number;
  nombreFuncionario: string;
  telFuncionario: string;
  cargo: string;
}

export interface Localidad {
  id: number;
  nombre: string;
  idMunicipio: number;
}

export interface TipoVestimenta {
  id_vestimenta: number;
  tipo_vestimenta: string;
}
export const useEstados = () => {
  return useQuery<Estado[]>({
    queryKey: ["estados"],
    queryFn: async () => {
      const response = await agendaApi.get("/Estado");
      return response.data;
    },
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};

export const useMunicipios = (idEstado?: number) => {
  return useQuery<Municipio[]>({
    queryKey: ["municipios", idEstado],
    queryFn: async () => (await agendaApi.get(`/Municipio/${idEstado}`)).data,
    enabled: !!idEstado,
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};

export const useFuncionariosGestion = () => {
  return useQuery<Funcionario[]>({
    queryKey: ["funcionariosGestion"],
    queryFn: async () => (await agendaApi.get(`/Eventos/funcionarios`)).data,
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};

export const useFuncionarios = () => {
  return useQuery<Funcionario2[]>({
    queryKey: ["funcionarios"],
    queryFn: async () => (await agendaApi.get(`/Funcionarios`)).data,
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};

export const useFuncionariosAuth = () => {
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;

  return useQuery<Funcionario2[]>({
    queryKey: ["useFuncionariosAuth", userId],
    queryFn: async () => (await agendaApi.get(`/Funcionarios/ByUserAuth`)).data,
    enabled: !!userId, // Solo ejecuta si hay un userId
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};

export const useTipoVestimenta = () => {
  return useQuery<TipoVestimenta[]>({
    queryKey: ["tipovestimenta"],
    queryFn: async () => (await agendaApi.get(`/TipoVestimenta`)).data,
    staleTime: 5 * 60 * 1000,
    gcTime: 10 * 60 * 1000,
  });
};

// Hook compuesto para obtener todo y formatear para los combos
export const useLocationData = (
  selectedEstado?: number,
  //selectedMunicipio?: number
) => {
  const estados = useEstados();
  const municipios = useMunicipios(selectedEstado);
  const funcionariosGestion = useFuncionariosGestion();
  const funcionarios = useFuncionarios();
  const funcionariosAuth = useFuncionariosAuth();
  const tipoVestimenta = useTipoVestimenta();
  //const localidadesQuery = useLocalidades(selectedMunicipio);

  return {
    // Estados
    estados: estados.data || [],
    estadosLoading: estados.isLoading,
    estadosError: estados.error,
    // Municipios
    municipios: municipios.data || [],
    municipiosLoading: municipios.isLoading,
    municipiosError: municipios.error,

    // Funcionarios
    funcionariosGestion: funcionariosGestion.data || [],
    funcionariosGestionLoading: funcionariosGestion.isLoading,
    funcionariosGestionError: funcionariosGestion.error,

    // Funcionarios
    funcionarios: funcionarios.data || [],
    funcionariosLoading: funcionarios.isLoading,
    funcionariosError: funcionarios.error,

    // Funcionarios Auth
    funcionariosAuth: funcionariosAuth.data || [],
    funcionariosAuthLoading: funcionariosAuth.isLoading,
    funcionariosAuthError: funcionariosAuth.error,

    // Tipo Vestimenta
    tipoVestimenta: tipoVestimenta.data || [],
    tipoVestimentaLoading: tipoVestimenta.isLoading,
    tipoVestimentaError: tipoVestimenta.error,

    // Estados generales
    isLoading:
      estados.isLoading ||
      municipios.isLoading ||
      funcionarios.isLoading ||
      funcionariosGestion.isLoading ||
      tipoVestimenta.isLoading,

    hasError: !!estados.error || !!estados.error || !!estados.error,
    // Funciones para invalidar cache si necesitas refrescar
    refetchEstados: estados.refetch,
    refetchMunicipios: estados.refetch,
    refetchFuncionariosGestion: funcionariosGestion.refetch,
    refetchFuncionariosAuth: funcionariosAuth.refetch,
    refetchFuncionarios: funcionarios.refetch,
    refetchTipoVestimenta: tipoVestimenta.refetch,
  };
};

// Hook adicional para obtener datos específicos por ID (útil para edición)
export const useLocationById = (estadoId?: number, municipioId?: number) => {
  const { estados, municipios } = useLocationData(estadoId);

  const selectedEstado = estados.find((e) => e.idEstado === estadoId);
  const selectedMunicipio = municipios.find((m) => m.idMpio === municipioId);

  return {
    selectedEstado,
    selectedMunicipio,
    estados,
    municipios,
  };
};
