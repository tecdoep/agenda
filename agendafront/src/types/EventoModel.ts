const TIPOEVENTO = {
  propietario: "propietario",
  compartido: "compartido",
} as const;

type TIPOEVENTO = (typeof TIPOEVENTO)[keyof typeof TIPOEVENTO];

type FuncionarioGestion = {
  idFuncionario: number;
  nombreFuncionario: string;
  cargo: string;
  agendaId: number;
};
type FuncionarioCompartido = {
  id: number;
  idFuncionario: number;
};
interface Event {
  idEvento?: number;
  nombreEvento: string;
  fecha: string;
  fin: string;
  lugar: string;
  nombreContacto: string;
  telContacto: string;
  noAsistentes: number;
  idEstado: number;
  nombreEstado: string;
  idMunicipio: number;
  nombreMunicipio: string;
  idLocalidad: number;
  idFuncionario: number;
  idFunSeguimiento?: number;
  nombreFuncionario: string;
  telFuncionario: string;
  idTipoVestimenta: number;
  nombreVestimenta: string;
  observaciones: string;
  instruccion: string;
  funcionariosGestion?: FuncionarioGestion[];
  funcionariosCompartidos?: FuncionarioCompartido[];
  color?: string;
  dia?: number;
  idEstatus: number;
  estatus: string;
  tipoEvento: TIPOEVENTO;
}

export interface EventSeg extends Event {
  idEstatusSeguimiento: number;
  nombreEstatusSeguimiento: string;
}

export interface EventSeguimiento {
  idEvento: number;
  nombreEvento: string;
  fecha: string;
  fin: string;
  lugar: string;
  idEstatusSeguimiento: number;
  nombreEstatusSeguimiento: string;
  funcionarioResponsable: string;
  municipio: string;
}

export interface Seguimiento extends Event {
  seguimientos: [
    {
      id?: number;
      estatus_Id?: string;
      estatus?: string;
      proyecto: string;
      acuerdos: string;
      resultados: string;
      observaciones: string;
      mejoras: string;
      seguimientoApoyo: [SeguimientoApoyo];
      seguimientoPersona: [TipoPersona];
      imagenes: [string];
    },
  ];
}

interface SeguimientoApoyo {
  hombres: number;
  mujeres: number;
  otros: number;
  totalApoyos: number;
  nombre: string;
  id: number;
}

interface TipoApoyo {
  id: number;
  nombre: string;
}

interface TipoPersona {
  id: number;
  nombre: string;
}

export interface Rol {
  id: number;
  nombre: string;
  descripcion: string;
}

interface SeguimientoData {
  idEvento: number;
  evento: string;
  fecha: string;
  asignado: string;
  estatus: string;
  municipio: string;
}

export { TIPOEVENTO };
export type {
  Event,
  SeguimientoApoyo,
  SeguimientoData,
  TipoApoyo,
  TipoPersona,
};

export type SearchCriteria = {
  search: string | null;
  idsEstatusSeguimientos: string[];
  idEstado: string | null;
  idsMunicipios: string[] | null;
  funcionario: string[] | null;
  finicio: Date | null;
  ffin: Date | null;
};
