import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import { type Event, TIPOEVENTO } from "@/types/EventoModel";
import { format } from "date-fns";
import { es } from "date-fns/locale";
import {
  Clock,
  FileSpreadsheet,
  MapPin,
  RefreshCcw,
  UserIcon,
} from "lucide-react";

interface EventCardProps {
  event: Event;
  isSelected: boolean;
  onSelect: (eventId: number, checked: boolean) => void;
  onEdit: (eventId: number) => void;
  onStatusChange: (event: Event) => void;
  getStatusColor: (status: number) => string;
}

export default function EventCard({
  event,
  isSelected,
  onSelect,
  onEdit,
  onStatusChange,
  getStatusColor,
}: EventCardProps) {
  const handleCheckboxChange = (checked: boolean | "indeterminate") => {
    if (typeof checked === "boolean") {
      onSelect(event.idEvento!, checked);
    }
  };

  return (
    <div className="flex items-center gap-1">
      {event.tipoEvento !== TIPOEVENTO.compartido && (
        <Checkbox
          checked={isSelected}
          onCheckedChange={handleCheckboxChange}
          className="shrink-0"
        />
      )}

      <div
        onClick={() => onEdit(event.idEvento!)}
        className="flex items-center gap-3 p-2 rounded-lg hover:bg-muted/50 transition-colors cursor-pointer flex-1"
      >
        <div
          className="self-stretch w-1 rounded-full"
          style={{ backgroundColor: event?.color || "#3B82F6" }}
        />

        <div className="flex-1 min-w-0">
          <p className="font-medium text-sm text-justify">
            {event?.nombreEvento}
          </p>

          <div className="flex flex-wrap sm:items-center text-xs text-slate-500 mt-2 gap-1 sm:gap-1">
            <div className="flex items-center gap-1">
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
          </div>

          <div className="mt-2 pt-2 border-t border-slate-100 flex justify-start items-start gap-4 flex-col md:flex-row ">
            <div className="flex items-center gap-1">
              <span
                className={`inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-xs font-medium shadow text-white ${getStatusColor(
                  event.idEstatus,
                )}`}
              >
                {event.estatus}
              </span>
              <span className="text-xs text-slate-400">
                ID: #{event.idEvento!.toString().padStart(4, "0")}
              </span>
            </div>
            <div className="flex">
              {event.tipoEvento === TIPOEVENTO.compartido && (
                <span className="text-xs inline-flex bg-amber-100 text-amber-700 shadow items-center gap-1.5 px-3 py-0.5 rounded-full">
                  <FileSpreadsheet size={12} />
                  Compartido por
                </span>
              )}
              <span className="text-xs inline-flex bg-green-100 text-green-700 shadow items-center gap-1.5 px-2 py-0.5 rounded-full">
                <UserIcon size={12} />
                {event?.nombreFuncionario}
              </span>
            </div>
          </div>
        </div>
      </div>

      {event.tipoEvento !== TIPOEVENTO.compartido && (
        <Button
          variant="ghost"
          size="sm"
          onClick={(e) => {
            e.stopPropagation();
            onStatusChange(event);
          }}
          className="shrink-0"
          title="Cambiar estatus"
        >
          <RefreshCcw className="h-4 w-4" />
        </Button>
      )}
    </div>
  );
}
