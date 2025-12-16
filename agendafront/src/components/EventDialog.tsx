import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { MultiSelectCombobox } from "@/components/ui/multi-select-combobox";
import { Textarea } from "@/components/ui/textarea";
import { useLocationData } from "@/hooks/useLocationData";
import { type Event } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import { useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";
import { FormSkeleton } from "./FormSkeleton";
import { Combobox } from "./ui/combobox";

interface EventDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  event?: Event | null;
  date?: Date | null;
  onSuccess: () => void;
}

const eventSchema = z.object({
  nombre_evento: z.string().min(1, "El nombre del evento es requerido"),
  fecha: z.string().min(1, "La fecha es requerida"),
  fin: z.string().min(1, "La fecha de fin es requerida"),
  lugar: z.string().min(1, "El lugar es requerido"),
  nombre_contacto: z.string().min(1, "El nombre del contacto es requerido"),
  tel_contacto: z.string().length(10, "El teléfono es requerido de 10 digitos"),
  no_asistentes: z
    .number()
    .min(0, "El número de asistentes debe ser mayor o igual a 0"),
  idEstado: z.number().min(1, "Selecciona un estado"),
  idMpio: z.number().min(1, "Selecciona un municipio"),
  idLocalidad: z.number(),
  funcionario: z.number().min(1, "El funcionario es requerido"),
  tel_funcionario: z
    .string()
    .length(10, "El teléfono del funcionario es requerido de 10 digitos"),
  tipo_vestimenta: z.number().min(1, "El tipo de vestimenta es requerido"),
  observaciones: z.string(),
  fungestion: z.array(z.string()),
  color: z.string(),
});

type EventFormData = z.infer<typeof eventSchema>;

const eventColors = [
  { name: "Azul", value: "#3B82F6" },
  { name: "Púrpura", value: "#8B5CF6" },
  { name: "Rosa", value: "#EC4899" },
  { name: "Verde", value: "#10B981" },
  { name: "Naranja", value: "#F59E0B" },
];

const formatDateTimeLocal = (date: Date): string => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");
  const hours = String(date.getHours()).padStart(2, "0");
  const minutes = String(date.getMinutes()).padStart(2, "0");

  return `${year}-${month}-${day}T${hours}:${minutes}`;
};

export function EventDialog({
  open,
  onOpenChange,
  event,
  date,
  onSuccess,
}: EventDialogProps) {
  const [loading, setLoading] = useState(false);
  const [errorServer, setErrorServer] = useState("");
  const {
    estados,
    municipios,
    funcionariosGestion,
    funcionarios,
    tipoVestimenta,
    isLoading,
  } = useLocationData(Number(event?.idEstado) || 7);

  const {
    register,
    handleSubmit,
    control,
    formState: { errors },
    reset,
  } = useForm<EventFormData>({
    resolver: zodResolver(eventSchema),
    defaultValues: {
      nombre_evento: event?.nombre_evento || "",
      fecha:
        event?.fecha || date?.toISOString() || formatDateTimeLocal(new Date()),
      fin: event?.fin || date?.toISOString() || formatDateTimeLocal(new Date()),
      lugar: event?.lugar || "",
      nombre_contacto: event?.nombre_contacto || "",
      tel_contacto: event?.tel_contacto || "",
      no_asistentes: event?.no_asistentes || 0,
      idEstado: event?.idEstado || 7,
      idMpio: event?.idMpio || 180,
      idLocalidad: event?.idLocalidad || 0,
      funcionario: event?.funcionario || 1,
      tel_funcionario: event?.tel_funcionario || "",
      tipo_vestimenta: event?.tipo_vestimenta || 1,
      observaciones: event?.observaciones || "",
      color: event?.color || "#3B82F6",
      fungestion: event?.fungestion || [],
    },
  });

  useEffect(() => {
    if (open) {
      const formValues = {
        nombre_evento: event?.nombre_evento || "",
        fecha:
          event?.fecha ||
          date?.toISOString() ||
          formatDateTimeLocal(new Date()),
        fin:
          event?.fin || date?.toISOString() || formatDateTimeLocal(new Date()),
        lugar: event?.lugar || "",
        nombre_contacto: event?.nombre_contacto || "",
        tel_contacto: event?.tel_contacto || "",
        no_asistentes: event?.no_asistentes || 0,
        idEstado: event?.idEstado || 7,
        idMpio: event?.idMpio || 180,
        idLocalidad: event?.idLocalidad || 0,
        funcionario: event?.funcionario || 1,
        tel_funcionario: event?.tel_funcionario || "",
        tipo_vestimenta: event?.tipo_vestimenta || 1,
        observaciones: event?.observaciones || "",
        color: event?.color || "#3B82F6",
        fungestion: event?.fungestion || [],
      };
      reset(formValues);
    }
  }, [date, event, open, reset]);

  const onSubmit = async (data: EventFormData) => {
    setLoading(true);
    console.log(data);
    try {
      if (event?.id_evento) {
        await agendaApi.put(`/Eventos/${event.id_evento}`, data);
      } else {
        await agendaApi.post("/Eventos", data);
      }
      onSuccess();
      onOpenChange(false);
      reset();
      toast.success(
        event?.id_evento
          ? "Evento actualizado exitosamente!"
          : "Evento guardado exitosamente!"
      );
    } catch (error) {
      setErrorServer("Error al guardar el evento" + error);
      console.error("Error al guardar el evento:", error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="!max-w-2xl max-h-[90vh] overflow-y-auto w-[98vw]">
        <DialogHeader>
          <DialogTitle>{event ? "Editar Evento" : "Nuevo Evento"}</DialogTitle>
          <DialogDescription>
            {event
              ? "Modifica los detalles del evento"
              : "Completa los detalles del nuevo evento"}
          </DialogDescription>
        </DialogHeader>
        {isLoading ? (
          <FormSkeleton />
        ) : (
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
            {errorServer && (
              <p className="text-sm text-red-500">
                {JSON.stringify(errorServer)}
              </p>
            )}
            <div className="grid gap-4 md:grid-cols-2">
              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="nombre_evento">Título *</Label>
                <Textarea
                  id="nombre_evento"
                  {...register("nombre_evento")}
                  placeholder="Reunión importante..."
                  rows={3}
                />
                {errors.nombre_evento && (
                  <p className="text-sm text-red-500">
                    {errors.nombre_evento.message}
                  </p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor="fecha">Fecha Inicio *</Label>
                <Input
                  id="fecha"
                  type="datetime-local"
                  {...register("fecha")}
                  required
                />
                {errors.fecha && (
                  <p className="text-sm text-red-500">{errors.fecha.message}</p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor="fin">Fecha Fin *</Label>
                <Input
                  id="fin"
                  type="datetime-local"
                  {...register("fin")}
                  required
                />
                {errors.fin && (
                  <p className="text-sm text-red-500">{errors.fin.message}</p>
                )}
              </div>
              <div className="space-y-2">
                <Label htmlFor="idEstado">Estado:</Label>
                <Controller
                  name="idEstado"
                  control={control}
                  render={({ field }) => (
                    <Combobox
                      items={estados.map((e) => ({
                        value: e.idEstado.toString(),
                        label: e.estado,
                      }))}
                      defaultSelected={field.value?.toString() || "7"}
                      placeholder="Selecciona Estado"
                      onValueChange={(value) => field.onChange(Number(value))}
                    />
                  )}
                />
                {errors.idEstado && (
                  <p className="text-red-500 text-sm">
                    {errors.idEstado.message}
                  </p>
                )}
              </div>
              <div className="space-y-2">
                <Label htmlFor="idMpio">Municipio:</Label>
                <Controller
                  name="idMpio"
                  control={control}
                  render={({ field }) => (
                    <Combobox
                      items={municipios.map((m) => ({
                        value: m.idMpio.toString(),
                        label: m.municipio,
                      }))}
                      defaultSelected="180"
                      placeholder="Selecciona Municipio"
                      onValueChange={(value) => field.onChange(Number(value))}
                    />
                  )}
                />
                {errors.idMpio && (
                  <p className="text-red-500 text-sm">
                    {errors.idMpio.message}
                  </p>
                )}
              </div>

              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="lugar">Lugar</Label>
                <Input
                  id="lugar"
                  {...register("lugar")}
                  placeholder="Sala de conferencias"
                />
                {errors.lugar && (
                  <p className="text-sm text-red-500">{errors.lugar.message}</p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor="nombre_contacto">Nombre del Contacto</Label>
                <Input
                  id="nombre_contacto"
                  {...register("nombre_contacto")}
                  placeholder="Juan Perez"
                />
                {errors.nombre_contacto && (
                  <p className="text-sm text-red-500">
                    {errors.nombre_contacto.message}
                  </p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor="tel_contacto">Teléfono del Contacto</Label>
                <Input
                  id="tel_contacto"
                  {...register("tel_contacto")}
                  placeholder="1234567890"
                />
                {errors.tel_contacto && (
                  <p className="text-sm text-red-500">
                    {errors.tel_contacto.message}
                  </p>
                )}
              </div>
              <div className="space-y-2">
                <Label htmlFor="no_asistentes"> Asistentes</Label>
                <Input
                  id="no_asistentes"
                  type="number"
                  {...register("no_asistentes", { valueAsNumber: true })}
                  placeholder="10"
                />
                {errors.no_asistentes && (
                  <p className="text-sm text-red-500">
                    {errors.no_asistentes.message}
                  </p>
                )}
              </div>
              <div className="space-y-3">
                <Label htmlFor="funcionario">Funcionario:</Label>
                <Controller
                  name="funcionario"
                  control={control}
                  render={({ field }) => (
                    <Combobox
                      items={funcionarios.map((f) => ({
                        value: f.id_funcionario.toString(),
                        label: f.nombre_funcionario,
                      }))}
                      defaultSelected="1"
                      placeholder="Selecciona Funcionario"
                      onValueChange={(value) => field.onChange(Number(value))}
                    />
                  )}
                />
                {errors.funcionario && (
                  <p className="text-red-500 text-sm">
                    {errors.funcionario.message}
                  </p>
                )}
              </div>
              <div className="space-y-2">
                <Label htmlFor="tel_funcionario">
                  Teléfono del Funcionario
                </Label>
                <Input
                  id="tel_funcionario"
                  {...register("tel_funcionario")}
                  placeholder="1234567890"
                />
                {errors.tel_funcionario && (
                  <p className="text-sm text-red-500">
                    {errors.tel_funcionario.message}
                  </p>
                )}
              </div>
              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="tipo_vestimenta">Vestimenta</Label>
                <Controller
                  name="tipo_vestimenta"
                  control={control}
                  render={({ field }) => (
                    <div className=" flex flex-row gap-4 items-center ">
                      {tipoVestimenta.map((vestimenta) => (
                        <button
                          key={vestimenta.id_vestimenta}
                          type="button"
                          onClick={() =>
                            field.onChange(vestimenta.id_vestimenta)
                          }
                          className={` p-2 rounded-sm text-white transition-transform hover:scale-110 ${
                            field.value === vestimenta.id_vestimenta
                              ? "border-foreground scale-110 bg-foreground"
                              : "border-transparent  bg-primary"
                          }`}
                        >
                          {vestimenta.tipo_vestimenta}
                        </button>
                      ))}
                    </div>
                  )}
                />
              </div>

              <div className="space-y-2 md:col-span-2">
                <Label htmlFor="observaciones">Observaciones</Label>
                <Textarea
                  id="observaciones"
                  {...register("observaciones")}
                  placeholder="Detalles del evento..."
                  rows={3}
                />
                {errors.observaciones && (
                  <p className="text-sm text-red-500">
                    {errors.observaciones.message}
                  </p>
                )}
              </div>

              <div className="space-y-2 md:col-span-2">
                <Label>Color del evento</Label>
                <Controller
                  name="color"
                  control={control}
                  render={({ field }) => (
                    <div className="flex gap-2">
                      {eventColors.map((color) => (
                        <button
                          key={color.value}
                          type="button"
                          onClick={() => field.onChange(color.value)}
                          className={`h-10 w-10 rounded-full border-2 transition-transform hover:scale-110 ${
                            field.value === color.value
                              ? "border-foreground scale-110"
                              : "border-transparent"
                          }`}
                          style={{ backgroundColor: color.value }}
                          title={color.name}
                        />
                      ))}
                    </div>
                  )}
                />
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="fungestion">
                ¿Agendar en el sistema de Gestión?
              </Label>
              <Controller
                name="fungestion"
                control={control}
                render={({ field }) => (
                  <MultiSelectCombobox
                    options={funcionariosGestion.map((f) => ({
                      value: f.idFun.toString(),
                      label: f.funcionario || "Vacante",
                    }))}
                    placeholder="Seleccionar Funcionarios..."
                    searchPlaceholder="Buscar Funcionarios..."
                    showBadges={false}
                    maxLabels={3}
                    value={field.value}
                    onChange={field.onChange}
                  />
                )}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4">
              <Button
                type="button"
                variant="outline"
                onClick={() => onOpenChange(false)}
              >
                Cancelar
              </Button>
              <Button type="submit" disabled={loading}>
                {loading ? "Guardando..." : event ? "Actualizar" : "Crear"}
              </Button>
            </div>
          </form>
        )}
      </DialogContent>
    </Dialog>
  );
}
