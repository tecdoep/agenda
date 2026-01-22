const TIPOEVENTO = {
  propietario: "propietario",
  compartido: "compartido",
} as const;

type TIPOEVENTO = (typeof TIPOEVENTO)[keyof typeof TIPOEVENTO];

interface FuncionarioGestion {
  idFuncionario: number;
  nombreFuncionario: string;
  cargo: string;
  agendaId: number;
}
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
  nombreFuncionario: string;
  telFuncionario: string;
  idTipoVestimenta: number;
  nombreVestimenta: string;
  observaciones: string;
  instruccion: string;
  funcionariosGestion?: FuncionarioGestion[];
  color?: string;
  dia?: number;
  idEstatus: number;
  estatus: string;
  tipoEvento: TIPOEVENTO;
}

export { TIPOEVENTO };
export type { Event };
