export interface Event {
  id_evento?: number;
  nombre_evento: string;
  fecha: string;
  fin: string;
  lugar: string;
  nombre_contacto: string;
  tel_contacto: string;
  no_asistentes: number;
  idEstado: number;
  idMpio: number;
  idLocalidad: number;
  funcionario: number;
  tel_funcionario: string;
  tipo_vestimenta: number;
  observaciones: string;
  fungestion?: string[];
  color?: string;
  dia?: number;
  municipio?: string;
}
