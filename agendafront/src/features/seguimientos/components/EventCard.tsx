import type { FormatoReporte } from "@/components/ui/dialog-report";
import { getStatusColor } from "@/features/dashboard/utils/eventUtils";
import { type Event, TIPOEVENTO } from "@/types/EventoModel";
import { format } from "date-fns";
import { es } from "date-fns/locale";
import {
  ArrowRight,
  Clock,
  DownloadIcon,
  FileSpreadsheet,
  Loader,
  MapPin,
  UserIcon,
} from "lucide-react";
import { Link } from "react-router-dom";

interface EventCardProps {
  event: Event;
  showDetails: (event: Event) => void;
  downloadFicha?: (event: Event, formato: FormatoReporte) => void;  
  isActive?: boolean;
}

export default function EventCard({
  event,
  showDetails,
  isActive = false,  
  downloadFicha,
}: EventCardProps) {
  return (
    <div
      className={`flex flex-col md:flex-row hover:border hover:border-pink-200 items-center gap-3 p-2 rounded-lg hover:bg-muted/50 transition-colors cursor-pointer flex-1 ${
        isActive ? "bg-amber-100/30" : "bg-muted/50"
      }`}
    >
      <div
        onClick={() => showDetails(event)}
        className="flex  items-center gap-3 p-2 rounded-lg cursor-pointer flex-1"
      >
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-3 mb-3">
            <span
              className={`inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-xs font-medium shadow text-white ${getStatusColor(
                event.idEstatus,
              )}`}
            >
              {event.estatus}
            </span>
            <span className="text-sm text-semibold">
              ID: #{event.idEvento!.toString().padStart(4, "0")}
            </span>
          </div>
          <p className="font-medium text-sm text-justify">
            {event?.nombreEvento}
          </p>

          <div className="flex flex-wrap sm:items-center text-xs text-slate-500 mt-2 gap-1 sm:gap-1">
            <div className="flex items-center gap-3">
              <Clock size={12} />
              {format(new Date(event.fecha), "HH:mm", { locale: es })}
            </div>
            <div className="flex items-center gap-1">
              <MapPin size={12} />
              {event?.lugar}
            </div>
            <div className="flex items-center gap-1">
              <MapPin size={12} />
              {event?.nombreMunicipio}
            </div>

            {event.tipoEvento === TIPOEVENTO.compartido && (
              <div className="flex items-center gap-1">
                <FileSpreadsheet size={12} />
                Compartido por {event?.nombreFuncionario}
              </div>
            )}
          </div>

          <div className="mt-2 pt-2 border-t border-slate-100 flex justify-start items-start gap-4 flex-col md:flex-row ">
            <div className="flex">
              <span className="text-xs inline-flex bg-green-100 text-green-700 shadow items-center gap-1.5 px-2 py-0.5 rounded-full">
                <UserIcon size={12} />
                {event?.nombreFuncionario}
              </span>
            </div>
          </div>
        </div>
      </div>
      <div className="flex items-center md:justify-end w-full md:w-auto gap-3">
        <Link
          title="Seguimiento"
          to={`/seguimientos/${event.idEvento}`}
          className="w-full md:w-40 bg-accent text-white py-3 px-3 rounded-2xl font-bold text-sm flex items-center justify-center gap-2 hover:bg-teal-500 transition-all duration-300 shadow-xl shadow-slate-200 active:scale-[0.97]"
        >
          Dar seguimiento
          <ArrowRight size={18} />
        </Link>
        {downloadFicha && (
          <button
            title="Descargar ficha de seguimiento"
            onClick={() => downloadFicha(event, "PDF")}
            className="w-full md:w-40 bg-primary text-white py-3 px-3 rounded-2xl font-bold text-sm flex items-center justify-center gap-2 hover:bg-pink-500 transition-all duration-300 shadow-xl shadow-slate-200 active:scale-[0.97]"
            disabled={isActive}
          >
            {isActive ? (
              <>
                <Loader className="h-4 w-4 mr-2 animate-spin" />
                Descargando...
              </>
            ) : (
              <>
                <DownloadIcon size={18} />
                Ficha
              </>
            )}
          </button>
        )}
      </div>
    </div>
  );
}
