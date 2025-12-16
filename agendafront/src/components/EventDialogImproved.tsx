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
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import { useLocationData } from "@/hooks/useLocationData";
import { type Event } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  Calendar,
  Loader,
  RefreshCcw,
  Save,
  Settings,
  Users,
} from "lucide-react";
import { useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";
import { Combobox } from "./ui/combobox";

interface EventDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  event?: Event | null;
  date?: Date | null;
  onSuccess: () => void;
}

const eventSchema = z
  .object({
    nombre_evento: z.string().min(1, "El nombre del evento es requerido"),
    fecha: z.string().min(1, "La fecha es requerida"),
    fin: z.string().min(1, "La fecha es requerida"),
    lugar: z.string().min(1, "El lugar es requerido"),
    nombre_contacto: z.string().min(1, "El nombre del contacto es requerido"),
    tel_contacto: z
      .string()
      .length(10, "El teléfono es requerido de 10 digitos"),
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
  })
  .refine(
    (data) => {
      if (data.fecha && data.fin) {
        return new Date(data.fin) >= new Date(data.fecha);
      }
      return true;
    },
    {
      message: "La fecha de fin debe ser posterior a la fecha de inicio",
      path: ["fin"],
    }
  );

type EventFormData = z.infer<typeof eventSchema>;

const formatDateTimeLocal = (date: Date): string => {
  //return date.toISOString().slice(0, 16);
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");
  const hours = String(date.getHours()).padStart(2, "0");
  const minutes = String(date.getMinutes()).padStart(2, "0");

  return `${year}-${month}-${day}T${hours}:${minutes}`;
};

const eventColors = [
  { name: "Azul", value: "#3B82F6" },
  { name: "Púrpura", value: "#8B5CF6" },
  { name: "Rosa", value: "#EC4899" },
  { name: "Verde", value: "#10B981" },
  { name: "Naranja", value: "#F59E0B" },
];

export function EventDialogImproved({
  open,
  onOpenChange,
  event,
  date,
  onSuccess,
}: EventDialogProps) {
  const [loading, setLoading] = useState(false);
  const [errorServer, setErrorServer] = useState<string | null>(null);
  const finDate = new Date(date || new Date());
  finDate.setMinutes(finDate.getMinutes() + 30);

  const {
    estados,
    municipios,
    funcionariosGestion,
    funcionariosAuth,
    tipoVestimenta,
  } = useLocationData(Number(event?.idEstado) || 7);

  const {
    register,
    handleSubmit,
    control,
    formState: { errors },
    reset,
  } = useForm<EventFormData>({
    resolver: zodResolver(eventSchema),
    mode: "onChange",
    defaultValues: {
      nombre_evento: "",
      fecha: formatDateTimeLocal(new Date()),
      fin: formatDateTimeLocal(new Date()),
      lugar: "",
      nombre_contacto: "",
      tel_contacto: "",
      no_asistentes: 0,
      idEstado: 7,
      idMpio: 180,
      idLocalidad: 0,
      funcionario: 1,
      tel_funcionario: "",
      tipo_vestimenta: 1,
      observaciones: "",
      color: "#3B82F6",
      fungestion: [],
    },
  });

  useEffect(() => {
    if (open) {
      const formValues = {
        nombre_evento: event?.nombre_evento || "",
        fecha: event?.fecha || formatDateTimeLocal(date || new Date()),
        fin: event?.fin || formatDateTimeLocal(finDate),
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
    setErrorServer(null);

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
      setErrorServer("Error al guardar el evento");
      console.error("Error al guardar el evento:", error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="!max-w-4xl max-h-[90vh] overflow-hidden w-[98vw] ">
        <DialogHeader className="pb-1">
          <DialogTitle className="flex items-center gap-2 text-xl">
            <Calendar className="h-5 w-5 text-primary" />
            {event ? "Editar Evento" : "Nuevo Evento"}
          </DialogTitle>
          <DialogDescription className="text-base hidden md:block">
            {event
              ? "Modifica los detalles del evento"
              : "Completa la información del evento "}
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit(onSubmit)} className="space-y-2">
          {errorServer && (
            <div className="bg-destructive/10 border border-destructive/20 rounded-lg p-3">
              <p className="text-sm text-destructive font-medium">
                {errorServer}
              </p>
            </div>
          )}

          <Tabs defaultValue="basic" className="w-full">
            <TabsList className="grid w-full grid-cols-3 h-12 bg-slate-300">
              <TabsTrigger
                value="basic"
                className="flex items-center gap-2 text-xs sm:text-sm h-10"
              >
                <Calendar className="h-4 w-4" />
                <span className="truncate">Datos Generales</span>
              </TabsTrigger>
              <TabsTrigger
                value="contact"
                className="flex items-center gap-2 text-xs sm:text-sm h-10"
              >
                <Users className="h-4 w-4" />
                <span className="truncate">Contacto</span>
              </TabsTrigger>
              <TabsTrigger
                value="advanced"
                className="flex items-center gap-2 text-xs sm:text-sm h-10"
              >
                <Settings className="h-4 w-4" />
                <span className="truncate">Observaciones y Vinculación</span>
              </TabsTrigger>
            </TabsList>

            <div className="max-h-[60vh] overflow-y-auto px-1 mt-2">
              {/* Pestaña Básico */}
              <TabsContent value="basic" className="space-y-3 mt-0">
                <div className="grid gap-3">
                  <div className="space-y-2">
                    <Label
                      htmlFor="nombre_evento"
                      className="text-base font-semibold"
                    >
                      Título del Evento *
                    </Label>
                    <Textarea
                      id="nombre_evento"
                      {...register("nombre_evento")}
                      placeholder="Ej: Reunión de planeación estratégica 2024..."
                      rows={3}
                      className="resize-none text-base"
                    />
                    {errors.nombre_evento && (
                      <p className="text-sm text-red-500 font-medium">
                        {errors.nombre_evento.message}
                      </p>
                    )}
                  </div>
                  <div className="grid gap-6 md:grid-cols-2">
                    <div className="space-y-2">
                      <Label
                        htmlFor="fecha"
                        className="text-base font-semibold"
                      >
                        Fecha y Hora de Inicio *
                      </Label>
                      <Input
                        id="fecha"
                        type="datetime-local"
                        {...register("fecha")}
                        className="text-base h-10"
                      />
                      {errors.fecha && (
                        <p className="text-sm text-red-500 font-semibold">
                          {errors.fecha.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-2">
                      <Label htmlFor="fin" className="text-base font-semibold">
                        Fecha y Hora de Fin *
                      </Label>
                      <Input
                        id="fin"
                        type="datetime-local"
                        {...register("fin")}
                        className="text-base h-10"
                      />
                      {errors.fin && (
                        <p className="text-sm text-red-500 font-semibold">
                          {errors.fin.message}
                        </p>
                      )}
                    </div>
                  </div>

                  <div className="space-y-2">
                    <Label htmlFor="lugar" className="text-base font-semibold">
                      Lugar del Evento *
                    </Label>
                    <Input
                      id="lugar"
                      {...register("lugar")}
                      placeholder="Ej: Sala de juntas principal, Auditorio central..."
                      className="text-base h-10"
                    />
                    {errors.lugar && (
                      <p className="text-sm text-red-500 font-semibold">
                        {errors.lugar.message}
                      </p>
                    )}
                  </div>
                  <div className="grid gap-6 md:grid-cols-2">
                    <div className="space-y-3">
                      <Label
                        htmlFor="idEstado"
                        className="text-base font-medium"
                      >
                        Estado *
                      </Label>
                      <Controller
                        name="idEstado"
                        control={control}
                        render={({ field }) => (
                          <Combobox
                            className="h-10"
                            items={estados.map((e) => ({
                              value: e.idEstado.toString(),
                              label: e.estado,
                            }))}
                            defaultSelected={field.value?.toString() || "7"}
                            placeholder="Selecciona un estado..."
                            onValueChange={(value) =>
                              field.onChange(Number(value))
                            }
                          />
                        )}
                      />
                      {errors.idEstado && (
                        <p className="text-red-500 text-sm font-medium">
                          {errors.idEstado.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-3">
                      <Label htmlFor="idMpio" className="text-base font-medium">
                        Municipio *
                      </Label>
                      <Controller
                        name="idMpio"
                        control={control}
                        render={({ field }) => (
                          <Combobox
                            className="h-10"
                            items={municipios.map((m) => ({
                              value: m.idMpio.toString(),
                              label: m.municipio,
                            }))}
                            defaultSelected={field.value?.toString() || "180"}
                            placeholder="Selecciona un municipio..."
                            onValueChange={(value) =>
                              field.onChange(Number(value))
                            }
                          />
                        )}
                      />
                      {errors.idMpio && (
                        <p className="text-red-500 text-sm font-medium">
                          {errors.idMpio.message}
                        </p>
                      )}
                    </div>
                  </div>

                  <div className="grid gap-6 md:grid-cols-2 mb-2">
                    <div className="space-y-3">
                      <Label
                        htmlFor="no_asistentes"
                        className="text-base font-medium"
                      >
                        Número de Asistentes
                      </Label>
                      <Input
                        id="no_asistentes"
                        type="number"
                        min="0"
                        {...register("no_asistentes", { valueAsNumber: true })}
                        placeholder="0"
                        className="text-base h-10"
                      />
                      {errors.no_asistentes && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.no_asistentes.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-3">
                      <Label className="text-base font-medium">
                        Color del Evento
                      </Label>
                      <Controller
                        name="color"
                        control={control}
                        render={({ field }) => (
                          <div className="flex gap-3 flex-wrap items-center">
                            {eventColors.map((color) => (
                              <button
                                key={color.value}
                                type="button"
                                onClick={() => field.onChange(color.value)}
                                className={`h-9 w-9 rounded-full border-2 transition-all hover:scale-110 ${
                                  field.value === color.value
                                    ? "scale-110 border-black ring-2 ring-offset-2 ring-black"
                                    : "border-muted-foreground/30 hover:border-muted-foreground/60"
                                }`}
                                style={{ backgroundColor: color.value }}
                                title={color.name}
                              >
                                {field.value === color.value && (
                                  <span className="text-white">✓</span>
                                )}
                              </button>
                            ))}
                          </div>
                        )}
                      />
                    </div>
                  </div>
                </div>
              </TabsContent>
              {/* Pestaña Contacto */}
              <TabsContent value="contact" className="space-y-3 mt-0">
                <div className="space-y-3 ">
                  <Label htmlFor="tipo_vestimenta">Vestimenta</Label>
                  <Controller
                    name="tipo_vestimenta"
                    control={control}
                    render={({ field }) => (
                      <div className="grid md:grid-cols-5 grid-cols-2 gap-6 items-center justify-center pb-3 px-8 ">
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
                <div className="grid gap-6 md:grid-cols-2">
                  <div className="space-y-3">
                    <Label
                      htmlFor="nombre_contacto"
                      className="text-base font-medium"
                    >
                      Nombre del Contacto *
                    </Label>
                    <Input
                      id="nombre_contacto"
                      {...register("nombre_contacto")}
                      placeholder="Ej: Juan Pérez García"
                      className="text-base h-10"
                    />
                    {errors.nombre_contacto && (
                      <p className="text-sm text-red-500 font-medium">
                        {errors.nombre_contacto.message}
                      </p>
                    )}
                  </div>

                  <div className="space-y-3">
                    <Label
                      htmlFor="tel_contacto"
                      className="text-base font-medium"
                    >
                      Teléfono del Contacto *
                    </Label>
                    <Input
                      id="tel_contacto"
                      {...register("tel_contacto")}
                      placeholder="1234567890"
                      maxLength={10}
                      className="text-base h-10"
                    />
                    {errors.tel_contacto && (
                      <p className="text-sm text-red-500 font-medium">
                        {errors.tel_contacto.message}
                      </p>
                    )}
                  </div>

                  <div className="space-y-3">
                    <Label
                      htmlFor="funcionario"
                      className="text-base font-medium"
                    >
                      Funcionario Responsable *
                    </Label>
                    <Controller
                      name="funcionario"
                      control={control}
                      render={({ field }) => (
                        <Combobox
                          className="h-10"
                          items={funcionariosAuth.map((f) => ({
                            value: f.id_funcionario.toString(),
                            label: f.nombre_funcionario,
                          }))}
                          defaultSelected={field.value?.toString() || "1"}
                          placeholder="Selecciona un funcionario..."
                          onValueChange={(value) =>
                            field.onChange(Number(value))
                          }
                        />
                      )}
                    />
                    {errors.funcionario && (
                      <p className="text-red-500 text-sm font-medium">
                        {errors.funcionario.message}
                      </p>
                    )}
                  </div>

                  <div className="space-y-3">
                    <Label
                      htmlFor="tel_funcionario"
                      className="text-base font-medium"
                    >
                      Teléfono del Funcionario *
                    </Label>
                    <Input
                      id="tel_funcionario"
                      {...register("tel_funcionario")}
                      placeholder="1234567890"
                      maxLength={10}
                      className="text-base h-10"
                    />
                    {errors.tel_funcionario && (
                      <p className="text-sm text-red-500 font-medium">
                        {errors.tel_funcionario.message}
                      </p>
                    )}
                  </div>
                </div>
              </TabsContent>

              {/* Pestaña Avanzado */}
              <TabsContent value="advanced" className="space-y-3 mt-0">
                <div className="space-y-6">
                  <div className="space-y-3">
                    <Label
                      htmlFor="observaciones"
                      className="text-base font-medium"
                    >
                      Observaciones y Notas
                    </Label>
                    <Textarea
                      id="observaciones"
                      {...register("observaciones")}
                      placeholder="Detalles adicionales del evento, notas especiales, requerimientos técnicos, información importante..."
                      rows={6}
                      className="resize-none text-base"
                    />
                    {errors.observaciones && (
                      <p className="text-sm text-red-500 font-medium">
                        {errors.observaciones.message}
                      </p>
                    )}
                  </div>

                  <div className="space-y-3">
                    <Label
                      htmlFor="fungestion"
                      className="text-base font-medium"
                    >
                      Sistema de Gestión
                    </Label>
                    <p className="text-sm text-muted-foreground">
                      Selecciona los funcionarios que también deben tener este
                      evento en su agenda del sistema de gestión
                    </p>
                    <Controller
                      name="fungestion"
                      control={control}
                      render={({ field }) => (
                        <MultiSelectCombobox
                          className="h-10"
                          options={funcionariosGestion.map((f) => ({
                            value: f.idFun.toString(),
                            label: f.funcionario || "Vacante",
                          }))}
                          placeholder="Buscar y seleccionar funcionarios..."
                          searchPlaceholder="Escribir para buscar..."
                          showBadges={true}
                          maxLabels={4}
                          value={field.value}
                          onChange={field.onChange}
                        />
                      )}
                    />
                  </div>
                </div>
              </TabsContent>
            </div>
          </Tabs>

          <div className="flex justify-end gap-3 pt-6 border-t bg-background/80 backdrop-blur-sm">
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
              disabled={loading}
              className="min-w-[100px] h-11"
            >
              Cancelar
            </Button>
            <Button
              type="submit"
              disabled={loading}
              className="min-w-[120px] h-11"
            >
              {loading ? (
                <>
                  <Loader className="h-4 w-4 mr-2 animate-spin" />
                  Guardando...
                </>
              ) : event ? (
                <>
                  <RefreshCcw className="h-4 w-4 mr-2 " />
                  Actualizar Evento
                </>
              ) : (
                <>
                  <Save className="h-4 w-4 mr-2" />
                  Guardar Evento
                </>
              )}
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  );
}
