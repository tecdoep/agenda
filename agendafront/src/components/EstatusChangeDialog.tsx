import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Label } from "@/components/ui/label";
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import { useEstatus, type Estatus } from "@/hooks/useEstatus";

import { useState } from "react";
import { toast } from "sonner";

interface StatusChangeDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  currentStatus: number;
  selectedEvents: number[];
  eventTitle: string;
  onStatusChange: () => void;
}

const statusOptions: { value: number; color: string }[] = [
  { value: 1, color: "bg-yellow-500" },
  { value: 2, color: "bg-blue-500" },
  { value: 3, color: "bg-green-500" },
  { value: 4, color: "bg-gray-500" },
  { value: 5, color: "bg-red-500" },
  { value: 6, color: "bg-pink-500" },
  { value: 7, color: "bg-indigo-500" },
  { value: 8, color: "bg-orange-500" },
  { value: 9, color: "bg-teal-500" },
  { value: 10, color: "bg-lime-500" },
];

export function EstatusChangeDialog({
  open,
  onOpenChange,
  currentStatus,
  selectedEvents,
  eventTitle,
  onStatusChange,
}: StatusChangeDialogProps) {
  const { data: estatus } = useEstatus();

  const [selectedStatus, setSelectedStatus] = useState<Estatus | null>(
    estatus?.[currentStatus - 1] ?? null
  );

  const handleSave = async () => {
    if (!selectedStatus) return;
    try {
      await agendaApi.put(`/Eventos/estatus/${selectedStatus?.id}`, {
        IdsEventos: selectedEvents,
      });
      toast.success("Estatus cambiado exitosamente, espere un momento!");
      onStatusChange();
      onOpenChange(false);
    } catch (e) {
      toast.error("Ocurrio un error al cambiar el estatus:" + e);
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>Cambiar Estatus</DialogTitle>
          <DialogDescription>
            Selecciona el nuevo estatus para "{eventTitle}"
          </DialogDescription>
        </DialogHeader>

        <div className="py-4">
          <RadioGroup
            value={selectedStatus?.id.toString() ?? ""}
            onValueChange={(value) => {
              const status = estatus?.find((e) => e.id === +value);
              if (status) setSelectedStatus(status);
            }}
            className="space-y-3"
          >
            {estatus?.map((option) => (
              <div
                key={option.id}
                className="flex items-center space-x-3 p-3 rounded-lg border hover:bg-muted/50 transition-colors cursor-pointer"
                onClick={() => setSelectedStatus(option)}
              >
                <RadioGroupItem
                  value={option.id.toString()}
                  id={option.id.toString()}
                />
                <div className="flex items-center gap-3 flex-1">
                  <div
                    className={`h-3 w-3 rounded-full ${
                      statusOptions[option.id - 1].color
                    }`}
                  />
                  <Label
                    htmlFor={option.id.toString()}
                    className="cursor-pointer font-medium"
                  >
                    {option.nombre}
                  </Label>
                </div>
              </div>
            ))}
          </RadioGroup>
        </div>

        <div className="flex justify-end gap-2">
          <Button variant="outline" onClick={() => onOpenChange(false)}>
            Cancelar
          </Button>
          <Button onClick={handleSave} disabled={!selectedStatus}>
            Guardar
          </Button>
        </div>
      </DialogContent>
    </Dialog>
  );
}
