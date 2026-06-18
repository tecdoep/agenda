import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { MultiSelectCombobox } from "@/components/ui/multi-select-combobox";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Textarea } from "@/components/ui/textarea";
import AuthContext from "@/context/AuthContext";
import { useLocationData } from "@/hooks/useLocationData";
import { TIPOEVENTO, type Event } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import { useQueryClient } from "@tanstack/react-query";
import type { AxiosError } from "axios";
import {
  Calendar,
  Loader,
  RefreshCcw,
  Save,
  Settings,
  Users,
} from "lucide-react";
import { useContext, useEffect, useMemo, useState } from "react";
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
  onlyView?: boolean;
}

const eventSchema = z
  .object({
    NombreEvento: z.string().min(1, "El nombre del evento es requerido"),
    Fecha: z.string().min(1, "La fecha es requerida"),
    Fin: z.string().min(1, "La fecha es requerida"),
    Lugar: z.string().min(1, "El lugar es requerido"),
    NombreContacto: z.string().min(1, "El nombre del contacto es requerido"),
    TelContacto: z.string(),
    NoAsistentes: z
      .number()
      .min(0, "El número de asistentes debe ser mayor o igual a 0"),
    IdEstado: z.number().min(1, "Selecciona un estado"),
    IdMunicipio: z.number().min(1, "Selecciona un municipio"),
    IdLocalidad: z.number(),
    IdFuncionario: z.number().min(1, "El funcionario es requerido"),
    idFunSeguimiento: z.number(),
    TelFuncionario: z.string(),
    IdTipoVestimenta: z.number().min(1, "El tipo de vestimenta es requerido"),
    Observaciones: z.string(),
    Instruccion: z
      .string()
      .max(255, "La instrucción debe tener un máximo de 255 caracteres"),
    FuncionariosGestionIds: z.array(z.string()),
    FuncionariosCompartidosIds: z.array(z.string()),
    Color: z.string(),
  })
  .refine(
    (data) => {
      if (data.Fecha && data.Fin) {
        return new Date(data.Fin) >= new Date(data.Fecha);
      }
      return true;
    },
    {
      message: "La fecha de fin debe ser posterior a la fecha de inicio",
      path: ["Fin"],
    },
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
  onlyView,
}: EventDialogProps) {
  const queryClient = useQueryClient();
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;
  const [loading, setLoading] = useState(false);
  const [errorServer, setErrorServer] = useState<string | null>(null);
  const [selectedEstado, setSelectedEstado] = useState<number>(
    event?.idEstado || 7,
  );
  const [activeTab, setActiveTab] = useState("basic");

  const finDate = useMemo(() => date || new Date(), [date]);
  finDate.setMinutes(finDate.getMinutes() + 30);

  const {
    estados,
    municipios,
    funcionariosGestion,
    funcionariosAuth,
    funcionarios,
    tipoVestimenta,
  } = useLocationData(selectedEstado);

  const {
    register,
    handleSubmit,
    control,
    formState: { errors },
    reset,
    watch,
  } = useForm<EventFormData>({
    resolver: zodResolver(eventSchema),
    mode: "onChange",
    defaultValues: {
      NombreEvento: "",
      Fecha: formatDateTimeLocal(new Date()),
      Fin: formatDateTimeLocal(new Date()),
      Lugar: "",
      NombreContacto: "",
      TelContacto: "",
      NoAsistentes: 0,
      IdEstado: 7,
      IdMunicipio: 180,
      IdLocalidad: 0,
      IdFuncionario: 1,
      idFunSeguimiento: 0,
      TelFuncionario: "",
      IdTipoVestimenta: 1,
      Observaciones: "",
      Instruccion: "",
      Color: "#3B82F6",
      FuncionariosGestionIds: [],
      FuncionariosCompartidosIds: [],
    },
  });

  const watchEstado = watch("IdEstado");

  useEffect(() => {
    if (watchEstado) {
      setSelectedEstado(watchEstado);
    }
  }, [watchEstado]);

  useEffect(() => {
    if (Object.keys(errors).length > 0) {
      const errorFields = Object.keys(errors);
      const basicFields = [
        "NombreEvento",
        "Fecha",
        "Fin",
        "Lugar",
        "IdEstado",
        "IdMunicipio",
        "NoAsistentes",
        "Color",
      ];
      const contactFields = [
        "NombreContacto",
        "TelContacto",
        "IdFuncionario",
        "TelFuncionario",
        "IdTipoVestimenta",
      ];

      const advancedFields = [
        "Observaciones",
        "Instruccion",
        "FuncionariosGestionIds",
      ];
      if (errorFields.some((field) => basicFields.includes(field))) {
        setActiveTab("basic");
      } else if (errorFields.some((field) => contactFields.includes(field))) {
        setActiveTab("contact");
      } else if (errorFields.some((field) => advancedFields.includes(field))) {
        setActiveTab("advanced");
      }
    }
  }, [errors]);

  useEffect(() => {
    if (open) {
      const formValues = {
        NombreEvento: event?.nombreEvento || "",
        Fecha: event?.fecha || formatDateTimeLocal(date || new Date()),
        Fin: event?.fin || formatDateTimeLocal(finDate),
        Lugar: event?.lugar || "",
        NombreContacto: event?.nombreContacto || "",
        TelContacto: event?.telContacto || "",
        NoAsistentes: event?.noAsistentes || 0,
        IdEstado: event?.idEstado || 7,
        IdMunicipio: event?.idMunicipio || 180,
        IdLocalidad: event?.idLocalidad || 0,
        IdFuncionario: event?.idFuncionario || 1,
        idFunSeguimiento: event?.idFunSeguimiento || 0,
        TelFuncionario: event?.telFuncionario || "",
        IdTipoVestimenta: event?.idTipoVestimenta || 1,
        Observaciones: event?.observaciones || "",
        Instruccion: event?.instruccion || "",
        Color: event?.color || "#3B82F6",
        FuncionariosGestionIds:
          event?.funcionariosGestion?.map((fun) =>
            fun.idFuncionario.toString(),
          ) || [],
        FuncionariosCompartidosIds:
          event?.funcionariosCompartidos?.map((fun) =>
            fun.idFuncionario.toString(),
          ) || [],
      };
      reset(formValues);
    }
  }, [date, event, finDate, open, reset]);

  const onSubmit = async (data: EventFormData) => {
    setLoading(true);
    setErrorServer(null);
    try {
      if (event?.idEvento) {
        const response = await agendaApi.put(
          `/Eventos/${event.idEvento}`,
          data,
        );
        if (!response.data.success)
          throw new Error("Error al guardar el evento");
        updateData(event.idEvento, response.data.data);
        toast.success("Evento actualizado exitosamente!");
      } else {
        const response = await agendaApi.post("/Eventos", data);
        if (!response.data.success)
          throw new Error("Error al guardar el evento");
        newEventCache(response.data.data);
        toast.success("Evento guardado exitosamente!");
      }
      onOpenChange(false);
      reset();
      onSuccess();
    } catch (error: unknown) {
      const axiosError = error as AxiosError<{
        errors: Record<string, string[]>;
      }>;
      const errorsMesages = Object.entries(
        axiosError.response?.data?.errors || {},
      ).map(([, mensajes]) => {
        return (mensajes as string[])[0];
      });
      setErrorServer(`Error al guardar el evento: ${errorsMesages.join(", ")}`);
      console.error(
        "Error al guardar el evento del lado del servidor:" + errorsMesages,
      );
    } finally {
      setLoading(false);
    }
  };

  const updateData = (idEvento: number, formData: Event) => {
    const updatedEvent: Event = {
      nombreEvento: formData.nombreEvento,
      fecha: formData.fecha,
      fin: formData.fin,
      lugar: formData.lugar,
      nombreContacto: formData.nombreContacto,
      telContacto: formData.telContacto,
      noAsistentes: formData.noAsistentes,
      idEstado: formData.idEstado,
      idMunicipio: formData.idMunicipio,
      idLocalidad: formData.idLocalidad,
      idFuncionario: formData.idFuncionario,
      idFunSeguimiento: formData.idFunSeguimiento,
      telFuncionario: formData.telFuncionario,
      idTipoVestimenta: formData.idTipoVestimenta,
      observaciones: formData.observaciones,
      instruccion: formData.instruccion,
      color: formData.color,
      funcionariosGestion: formData.funcionariosGestion,
      funcionariosCompartidos: formData.funcionariosCompartidos,
      nombreEstado: formData.nombreEstado,
      nombreMunicipio: formData.nombreMunicipio,
      nombreFuncionario: formData.nombreFuncionario,
      nombreVestimenta: formData.nombreVestimenta,
      idEstatus: formData.idEstatus,
      estatus: formData.estatus,
      tipoEvento: formData.tipoEvento,
    };

    queryClient.setQueryData<Event[]>(
      ["eventosproximos", userId],
      (oldData) => {
        if (!oldData) return [];
        return oldData.map((evt) => {
          if (evt.idEvento === idEvento) {
            return {
              ...evt,
              ...updatedEvent,
            };
          }
          return evt;
        });
      },
    );

    queryClient.setQueryData<Event[]>(["eventos", userId], (oldData) => {
      if (!oldData) return [];
      return oldData.map((evt) => {
        if (evt.idEvento === idEvento) {
          return {
            ...evt,
            ...updatedEvent,
          };
        }
        return evt;
      });
    });
  };

  const newEventCache = (data: Event) => {
    const newEvent: Event = {
      idEvento: data.idEvento,
      nombreEvento: data.nombreEvento,
      fecha: data.fecha,
      fin: data.fin,
      lugar: data.lugar,
      nombreContacto: data.nombreContacto,
      telContacto: data.telContacto,
      noAsistentes: data.noAsistentes,
      idEstado: data.idEstado,
      idMunicipio: data.idMunicipio,
      idLocalidad: data.idLocalidad,
      idFuncionario: data.idFuncionario,
      idFunSeguimiento: data.idFunSeguimiento,
      telFuncionario: data.telFuncionario,
      idTipoVestimenta: data.idTipoVestimenta,
      observaciones: data.observaciones,
      instruccion: data.instruccion,
      color: data.color,
      funcionariosGestion: data.funcionariosGestion,
      funcionariosCompartidos: data.funcionariosCompartidos,
      nombreEstado: data.nombreEstado,
      nombreMunicipio: data.nombreMunicipio,
      nombreFuncionario: data.nombreFuncionario,
      nombreVestimenta: data.nombreVestimenta,
      idEstatus: data.idEstatus,
      estatus: data.estatus,
      tipoEvento: data.tipoEvento,
    };
    queryClient.setQueryData<Event[]>(
      ["eventosproximos", userId],
      (oldData) => {
        if (!oldData) return [newEvent];
        return [...oldData, newEvent];
      },
    );

    queryClient.setQueryData<Event[]>(["eventos", userId], (oldData) => {
      if (!oldData) return [newEvent];
      return [...oldData, newEvent];
    });
  };

  const funcionarioComputed = useMemo(() => {
    const sinFuncionario = { value: 0, label: "Seleccionar Funcionario" };
    const funs = funcionarios.map((f) => ({
      value: f.idFuncionario.toString(),
      label: f.nombreFuncionario,
    }));
    return [sinFuncionario, ...funs];
  }, [funcionarios]);

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="!max-w-4xl flex flex-col max-h-[80vh] overflow-hidden pb-4 pt-0 pl-0 pr-0">
        <DialogHeader className=" space-y-0 text-left flex-shrink-0 p-4 rounded-t-lg  ">
          <DialogTitle className="flex items-center gap-2 text-xl ">
            <Calendar className="h-5 w-5 text-primary" />
            {event ? "Editar Evento" : "Nuevo Evento"}
          </DialogTitle>
        </DialogHeader>
        <div className="flex-1 overflow-y-auto min-h-0 pl-4 pr-4">
          {errorServer && (
            <p className="ext-sm text-red-500 font-medium">{errorServer}</p>
          )}
          <form onSubmit={handleSubmit(onSubmit)}>
            <Tabs
              value={activeTab}
              onValueChange={setActiveTab}
              defaultValue="basic"
              className="w-full mt-0"
            >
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

              <div className=" px-1 mt-2">
                {/* Pestaña Básico */}
                <TabsContent value="basic" className="space-y-3 mt-0">
                  <div className="grid gap-3">
                    <div className="space-y-2">
                      <Label
                        htmlFor="NombreEvento"
                        className="text-base font-semibold"
                      >
                        Título del Evento *
                      </Label>
                      <Textarea
                        id="NombreEvento"
                        {...register("NombreEvento")}
                        placeholder="Ej: Reunión de planeación estratégica 2024..."
                        rows={3}
                        className="resize-none text-base"
                      />
                      {errors.NombreEvento && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.NombreEvento.message}
                        </p>
                      )}
                    </div>
                    <div className="grid gap-3 md:grid-cols-2">
                      <div className="space-y-2">
                        <Label
                          htmlFor="Fecha"
                          className="text-base font-semibold"
                        >
                          Fecha y Hora de Inicio *
                        </Label>
                        <Input
                          id="Fecha"
                          type="datetime-local"
                          {...register("Fecha")}
                          className="text-base h-10"
                        />
                        {errors.Fecha && (
                          <p className="text-sm text-red-500 font-semibold">
                            {errors.Fecha.message}
                          </p>
                        )}
                      </div>

                      <div className="space-y-2">
                        <Label
                          htmlFor="Fin"
                          className="text-base font-semibold"
                        >
                          Fecha y Hora de Fin *
                        </Label>
                        <Input
                          id="Fin"
                          type="datetime-local"
                          {...register("Fin")}
                          className="text-base h-10"
                        />
                        {errors.Fin && (
                          <p className="text-sm text-red-500 font-semibold">
                            {errors.Fin.message}
                          </p>
                        )}
                      </div>
                    </div>

                    <div className="space-y-2">
                      <Label
                        htmlFor="Lugar"
                        className="text-base font-semibold"
                      >
                        Lugar del Evento *
                      </Label>
                      <Input
                        id="Lugar"
                        {...register("Lugar")}
                        placeholder="Ej: Sala de juntas principal, Auditorio central..."
                        className="text-base h-10"
                      />
                      {errors.Lugar && (
                        <p className="text-sm text-red-500 font-semibold">
                          {errors.Lugar.message}
                        </p>
                      )}
                    </div>
                    <div className="grid gap-3 md:grid-cols-2">
                      <div className="space-y-3">
                        <Label
                          htmlFor="IdEstado"
                          className="text-base font-medium"
                        >
                          Estado *
                        </Label>
                        <Controller
                          name="IdEstado"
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
                        {errors.IdEstado && (
                          <p className="text-red-500 text-sm font-medium">
                            {errors.IdEstado.message}
                          </p>
                        )}
                      </div>

                      <div className="space-y-3">
                        <Label
                          htmlFor="IdMunicipio"
                          className="text-base font-medium"
                        >
                          Municipio *
                        </Label>
                        <Controller
                          name="IdMunicipio"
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
                        {errors.IdMunicipio && (
                          <p className="text-red-500 text-sm font-medium">
                            {errors.IdMunicipio.message}
                          </p>
                        )}
                      </div>
                    </div>

                    <div className="grid gap-3 md:grid-cols-2 mb-2">
                      <div className="space-y-3">
                        <Label
                          htmlFor="NoAsistentes"
                          className="text-base font-medium"
                        >
                          Número de Asistentes
                        </Label>
                        <Input
                          id="NoAsistentes"
                          type="number"
                          min="0"
                          {...register("NoAsistentes", {
                            valueAsNumber: true,
                          })}
                          placeholder="0"
                          className="text-base h-10"
                        />
                        {errors.NoAsistentes && (
                          <p className="text-sm text-red-500 font-medium">
                            {errors.NoAsistentes.message}
                          </p>
                        )}
                      </div>

                      <div className="space-y-3">
                        <Label
                          htmlFor="Color"
                          className="text-base font-medium"
                        >
                          Color del Evento
                        </Label>
                        <Controller
                          name="Color"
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
                    <Label htmlFor="IdTipoVestimenta">Vestimenta</Label>
                    <Controller
                      name="IdTipoVestimenta"
                      control={control}
                      render={({ field }) => (
                        <div className="grid md:grid-cols-5 grid-cols-2 gap-4 items-center justify-center pb-3 px-8 ">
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
                  <div className="grid gap-3 md:grid-cols-2">
                    <div className="space-y-3">
                      <Label
                        htmlFor="NombreContacto"
                        className="text-base font-medium"
                      >
                        Nombre del Contacto *
                      </Label>
                      <Input
                        id="NombreContacto"
                        {...register("NombreContacto")}
                        placeholder="Ej: Juan Pérez García"
                        className="text-base h-10"
                      />
                      {errors.NombreContacto && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.NombreContacto.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-3">
                      <Label
                        htmlFor="TelContacto"
                        className="text-base font-medium"
                      >
                        Teléfono del Contacto *
                      </Label>
                      <Input
                        id="TelContacto"
                        {...register("TelContacto")}
                        placeholder="Ej: 1234567890"
                        maxLength={10}
                        className="text-base h-10"
                      />
                      {errors.TelContacto && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.TelContacto.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-3">
                      <Label
                        htmlFor="IdFuncionario"
                        className="text-base font-medium"
                      >
                        Funcionario Responsable *
                      </Label>
                      {event?.tipoEvento === TIPOEVENTO.compartido ? (
                        <Label className="text-sm font-medium text-primary">
                          {event?.nombreFuncionario}
                        </Label>
                      ) : (
                        <Controller
                          name="IdFuncionario"
                          control={control}
                          render={({ field }) => (
                            <Combobox
                              className="h-10"
                              items={funcionariosAuth.map((f) => ({
                                value: f.idFuncionario.toString(),
                                label: f.nombreFuncionario,
                              }))}
                              defaultSelected={field.value?.toString() || "1"}
                              placeholder="Selecciona un funcionario..."
                              onValueChange={(value) =>
                                field.onChange(Number(value))
                              }
                            />
                          )}
                        />
                      )}
                      {errors.IdFuncionario && (
                        <p className="text-red-500 text-sm font-medium">
                          {errors.IdFuncionario.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-3">
                      <Label
                        htmlFor="TelFuncionario"
                        className="text-base font-medium"
                      >
                        Teléfono del Funcionario *
                      </Label>
                      <Input
                        id="TelFuncionario"
                        {...register("TelFuncionario")}
                        placeholder="1234567890"
                        maxLength={10}
                        className="text-base h-10"
                      />
                      {errors.TelFuncionario && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.TelFuncionario.message}
                        </p>
                      )}
                    </div>
                    <div className="space-y-3">
                      <Label className="text-base font-medium">
                        Compartir este evento con:
                      </Label>
                      <Controller
                        name="FuncionariosCompartidosIds"
                        control={control}
                        render={({ field }) => (
                          <MultiSelectCombobox
                            className="h-10"
                            options={funcionarios.map((f) => ({
                              value: f.idFuncionario.toString(),
                              label: f.nombreFuncionario,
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
                    <div className="space-y-3">
                      <Label className="text-base font-medium">
                        Funcionario Responsable del Seguimiento
                      </Label>
                      <Controller
                        name="idFunSeguimiento"
                        control={control}
                        render={({ field }) => (
                          <Combobox
                            className="h-10"
                            items={funcionarioComputed.map((f) => ({
                              value: f.value.toString(),
                              label: f.label,
                            }))}
                            defaultSelected={field.value?.toString() || "0"}
                            placeholder="Selecciona un funcionario..."
                            onValueChange={(value) =>
                              field.onChange(Number(value))
                            }
                          />
                        )}
                      />
                      {errors.idFunSeguimiento && (
                        <p className="text-red-500 text-sm font-medium">
                          {errors.idFunSeguimiento.message}
                        </p>
                      )}
                    </div>
                  </div>
                </TabsContent>

                {/* Pestaña Avanzado */}
                <TabsContent value="advanced" className="space-y-3 mt-0 mb-2">
                  <div className="space-y-6">
                    <div className="space-y-2">
                      <Label
                        htmlFor="Observaciones"
                        className="text-base font-medium"
                      >
                        Observaciones y Notas
                      </Label>
                      <Textarea
                        id="Observaciones"
                        {...register("Observaciones")}
                        placeholder="Detalles adicionales del evento, notas especiales, requerimientos técnicos, información importante..."
                        rows={6}
                        className="resize-none text-base"
                      />
                      {errors.Observaciones && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.Observaciones.message}
                        </p>
                      )}
                    </div>

                    <div className="space-y-2">
                      <Label
                        htmlFor="FuncionariosGestionIds"
                        className="text-base font-medium"
                      >
                        Sistema de Gestión
                      </Label>
                      <p className="text-sm text-muted-foreground">
                        Selecciona los funcionarios que también deben tener este
                        evento en su agenda del sistema de gestión
                      </p>
                      <Controller
                        name="FuncionariosGestionIds"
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
                    <div className="space-y-2">
                      <Label
                        htmlFor="instruccion"
                        className="text-base font-medium"
                      >
                        Instruccion
                      </Label>
                      <Textarea
                        id="instruccion"
                        {...register("Instruccion")}
                        placeholder="Detalles adicionales del evento, notas especiales, requerimientos técnicos, información importante..."
                        rows={3}
                        className="resize-none text-base"
                      />
                      {errors.Instruccion && (
                        <p className="text-sm text-red-500 font-medium">
                          {errors.Instruccion.message}
                        </p>
                      )}
                    </div>
                  </div>
                </TabsContent>
              </div>
            </Tabs>
          </form>
        </div>
        <DialogFooter className="flex-shrink-0 flex-row items-center justify-end border-t p-3  bg-background">
          <DialogClose asChild>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
              disabled={loading}
              className="min-w-[100px] h-11"
            >
              Cancelar
            </Button>
          </DialogClose>
          {!onlyView && event?.tipoEvento !== TIPOEVENTO.compartido && (
            <Button
              type="button"
              onClick={handleSubmit(onSubmit)}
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
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
