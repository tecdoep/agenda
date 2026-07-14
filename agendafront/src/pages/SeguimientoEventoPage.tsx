import { agendaApi } from "@/api/agenda.api";
import {
  Breadcrumb,
  BreadcrumbItem,
  BreadcrumbLink,
  BreadcrumbList,
  BreadcrumbPage,
  BreadcrumbSeparator,
} from "@/components/ui/breadcrumb";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { CardSkeleton } from "@/components/ui/CardSkeleton";
import { Combobox } from "@/components/ui/combobox";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { getStatusColor } from "@/features/dashboard/utils/eventUtils";
import { useImagen } from "@/features/seguimientos/hooks/useImagen";
import { useSeguimiento } from "@/features/seguimientos/hooks/useSeguimiento";
import { useSeguimientoCatalogos } from "@/features/seguimientos/hooks/useSeguimientoCatalogos";
import { useEstatus } from "@/hooks/useEstatus";
import type { SeguimientoApoyo } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import { useQueryClient } from "@tanstack/react-query";
import { format } from "date-fns";
import { es } from "date-fns/locale";
import {
  ArrowLeft,
  CheckCircle2,
  Clock,
  HandHelping,
  Loader,
  MapPin,
  Maximize2,
  Paperclip,
  Plus,
  Save,
  Text,
  Trash2,
  Users,
  X,
} from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { createPortal } from "react-dom";
import { Controller, useForm } from "react-hook-form";
import { Link, useNavigate } from "react-router-dom";
import { toast } from "sonner";
import { z } from "zod";

const seguimientoSchema = z.object({
  proyectoDonacion: z.string(),
  acuerdos: z.string().min(1, "Los acuerdos son requeridos"),
  resultados: z.string().min(1, "Los resultados son requeridos"),
  observaciones: z.string(),
  mejoras: z.string(),
  estatus_id: z.string().min(1, "Selecciona un estatus"),
});

type SeguimientoFormData = z.infer<typeof seguimientoSchema>;

interface ApoyoRow {
  id: number;
  nombre: string;
  hombres: number;
  mujeres: number;
  otros: number;
  totalApoyos: number;
}

interface PersonaRow {
  idTipoPersona: number;
  nombreTipoPersona: string;
}

export default function SeguimientoEventoPage() {
  const navigate = useNavigate();
  const [images, setImages] = useState<(string | null)[]>([
    null,
    null,
    null,
    null,
  ]);
  const [serverImageNames, setServerImageNames] = useState<(string | null)[]>([
    null,
    null,
    null,
    null,
  ]);
  const [imagesToDelete, setImagesToDelete] = useState<string[]>([]);
  const [imageFiles, setImageFiles] = useState<(File | null)[]>([
    null,
    null,
    null,
    null,
  ]);

  const [activeIndex, setActiveIndex] = useState<number | null>(null);
  const [viewingImage, setViewingImage] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement>(null);
  const { seguimientoData, isLoading, idEvento } = useSeguimiento();
  const { data: estatusList } = useEstatus();
  const { tiposApoyo, tiposPersona, isLoadingCatalogos } =
    useSeguimientoCatalogos();

  const existingSeg = seguimientoData?.seguimientos?.[0];
  const { fetchImages } = useImagen(idEvento ?? "");

  const isEditing = !!existingSeg?.id;

  const {
    register,
    handleSubmit,
    control,
    formState: { errors },
    reset,
  } = useForm<SeguimientoFormData>({
    resolver: zodResolver(seguimientoSchema),
    mode: "onChange",
    defaultValues: {
      proyectoDonacion: "",
      acuerdos: "",
      resultados: "",
      observaciones: "",
      mejoras: "",
      estatus_id: "",
    },
  });

  const [apoyos, setApoyos] = useState<ApoyoRow[]>([]);
  const [selectedApoyo, setSelectedApoyo] = useState("");
  const [hombres, setHombres] = useState(0);
  const [mujeres, setMujeres] = useState(0);
  const [otros, setOtros] = useState(0);
  const [personas, setPersonas] = useState<PersonaRow[]>([]);
  const [selectedPersona, setSelectedPersona] = useState("");
  const [isSaving, setIsSaving] = useState(false);
  const [serverError, setServerError] = useState<string | null>(null);
  const hasSyncedRef = useRef(false);
  const queryClient = useQueryClient();

  useEffect(() => {
    if (existingSeg && !hasSyncedRef.current) {
      hasSyncedRef.current = true;
      reset({
        acuerdos: existingSeg.acuerdos || "",
        resultados: existingSeg.resultados || "",
        observaciones: existingSeg.observaciones || "",
        proyectoDonacion: existingSeg.proyecto || "",
        mejoras: existingSeg.mejoras || "",
        estatus_id: String(existingSeg.estatus_Id ?? ""),
      });

      if (existingSeg.seguimientoApoyo) {
        setApoyos(
          existingSeg.seguimientoApoyo.map((a: SeguimientoApoyo) => ({
            id: a.id,
            nombre: a.nombre,
            hombres: a.hombres,
            mujeres: a.mujeres,
            otros: a.otros,
            totalApoyos: a.totalApoyos,
          })),
        );
      }

      if (existingSeg.seguimientoPersona) {
        setPersonas(
          existingSeg.seguimientoPersona.map((p) => ({
            idTipoPersona: p.id,
            nombreTipoPersona: p.nombre,
          })),
        );
      }
      if (existingSeg.imagenes?.length > 0) {
        const names: (string | null)[] = [null, null, null, null];
        existingSeg.imagenes.forEach((nombre: string, i: number) => {
          if (i < 4) names[i] = nombre;
        });
        setServerImageNames(names);
        fetchImages(existingSeg.imagenes).then(setImages);
      }
    }
  }, [existingSeg, reset, fetchImages]);

  const agregarApoyo = () => {
    if (!selectedApoyo) return;

    const tipo = tiposApoyo.find((t) => String(t.id) === selectedApoyo);

    if (!tipo) return;

    if (apoyos.some((a) => a.id === tipo.id)) {
      toast.warning("Este tipo de apoyo ya fue agregado.");
      return;
    }

    setApoyos((prev) => [
      ...prev,
      {
        id: tipo.id,
        nombre: tipo.nombre,
        hombres,
        mujeres,
        otros,
        totalApoyos: hombres + mujeres + otros,
      },
    ]);

    setSelectedApoyo("");
    setHombres(0);
    setMujeres(0);
    setOtros(0);
  };

  const eliminarApoyo = (idTipoApoyo: number) => {
    setApoyos((prev) => prev.filter((a) => a.id !== idTipoApoyo));
  };

  const agregarPersona = () => {
    if (!selectedPersona) return;

    const tipo = tiposPersona.find((t) => String(t.id) === selectedPersona);

    if (!tipo) return;

    if (personas.some((p) => p.idTipoPersona === tipo.id)) {
      toast.warning("Este tipo de persona ya fue agregado.");
      return;
    }

    setPersonas((prev) => [
      ...prev,
      { idTipoPersona: tipo.id, nombreTipoPersona: tipo.nombre },
    ]);

    setSelectedPersona("");
  };

  const eliminarPersona = (idTipoPersona: number) => {
    setPersonas((prev) =>
      prev.filter((p) => p.idTipoPersona !== idTipoPersona),
    );
  };

  const onSubmit = async (data: SeguimientoFormData) => {
    setIsSaving(true);
    try {
      const formData = new FormData();
      formData.append("proyectoDonacion", data.proyectoDonacion);
      formData.append("acuerdos", data.acuerdos);
      formData.append("estatus_id", data.estatus_id);
      formData.append("resultados", data.resultados);
      formData.append("observaciones", data.observaciones);
      formData.append("mejoras", data.mejoras);
      formData.append("idEvento", String(idEvento));
      formData.append(
        "seguimientoApoyo",
        JSON.stringify(
          apoyos.map((a) => ({
            idTipoApoyo: a.id,
            hombres: a.hombres,
            mujeres: a.mujeres,
            otros: a.otros,
            totalApoyos: a.hombres + a.mujeres + a.otros,
          })),
        ),
      );
      formData.append(
        "seguimientoPersona",
        JSON.stringify(
          personas.map((p) => ({ idTipoPersona: p.idTipoPersona })),
        ),
      );
      formData.append("imagenesEliminar", JSON.stringify(imagesToDelete));

      imageFiles.forEach((file) => {
        if (file) formData.append("imagenes", file);
      });

      const config = { headers: { "Content-Type": "multipart/form-data" } };

      if (isEditing) {
        const response = await agendaApi.put(
          `/eventos/${idEvento}/Seguimiento/${existingSeg.id}`,
          formData,
          config,
        );
        hasSyncedRef.current = false;
        const updatedData = response.data;
        queryClient.setQueryData(["seguimiento", idEvento], updatedData);
        toast.success("Seguimiento actualizado correctamente.");
      } else {
        const response = await agendaApi.post(
          `/eventos/${idEvento}/Seguimiento`,
          formData,
          config,
        );
        hasSyncedRef.current = false;
        const newSeguimiento = response.data;
        queryClient.setQueryData(["seguimiento", idEvento], newSeguimiento);
        toast.success("Seguimiento guardado correctamente.");
      }
    } catch (error: any) {
      toast.error("Ocurrió un error al guardar el seguimiento.");
      setServerError(JSON.stringify(error?.response?.data?.errors));
    } finally {
      setIsSaving(false);
    }
  };

  if (isLoading || isLoadingCatalogos) {
    return <CardSkeleton columnas={1} filas={1} />;
  }

  const apoyoItems = tiposApoyo.map((t) => ({
    value: String(t.id),
    label: t.nombre,
  }));

  const personaItems = tiposPersona.map((t) => ({
    value: String(t.id),
    label: t.nombre,
  }));

  const estatusItems = estatusList?.map((t) => ({
    value: String(t.id),
    label: t.nombre,
  }));

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file && activeIndex !== null) {
      const newFiles = [...imageFiles];
      newFiles[activeIndex] = file;
      setImageFiles(newFiles);
      const reader = new FileReader();
      reader.onloadend = () => {
        const newImages = [...images];
        newImages[activeIndex] = reader.result as string;
        setImages(newImages);
        e.target.value = "";
      };
      reader.readAsDataURL(file);
    }
  };

  const triggerFileInput = (index: number) => {
    setActiveIndex(index);
    if (fileInputRef.current) {
      fileInputRef.current.click();
    }
  };

  const openPreview = (img: string, e: React.MouseEvent) => {
    e.stopPropagation();
    setViewingImage(img);
  };

  const removeImage = (index: number, e: React.MouseEvent) => {
    e.stopPropagation();
    const serverName = serverImageNames[index];
    if (serverName) {
      setImagesToDelete((prev) => [...prev, serverName]);
      const newNames = [...serverImageNames];
      newNames[index] = null;
      setServerImageNames(newNames);
    }
    const newImages = [...images];
    newImages[index] = null;
    setImages(newImages);

    const newFiles = [...imageFiles];
    newFiles[index] = null;
    setImageFiles(newFiles);
  };

  return (
    <div className="mx-auto p-4 space-y-6">
      <Breadcrumb>
        <BreadcrumbList>
          <BreadcrumbItem>
            <BreadcrumbLink>
              <Link to="/seguimientos">Seguimientos</Link>
            </BreadcrumbLink>
          </BreadcrumbItem>
          <BreadcrumbSeparator />
          <BreadcrumbItem>
            <BreadcrumbLink>{idEvento}</BreadcrumbLink>
          </BreadcrumbItem>
          <BreadcrumbSeparator />
          <BreadcrumbItem>
            <BreadcrumbPage>Dar seguimiento</BreadcrumbPage>
          </BreadcrumbItem>
        </BreadcrumbList>
      </Breadcrumb>

      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-3xl font-bold">Seguimiento Evento</h1>
          <p className="text-muted-foreground">
            Aquí puedes realizar el seguimiento de un evento.
          </p>
        </div>
      </div>

      <div className="flex-1 overflow-y-auto min-h-0 pl-4 pr-4 space-y-6">
        {/* Info del evento */}
        <Card className="shadow-md">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <ArrowLeft
                size={22}
                className="cursor-pointer"
                onClick={() => navigate(-1)}
              />
              {seguimientoData?.nombreEvento}
            </CardTitle>
            <CardTitle className="flex items-center gap-2">
              <span
                className={`inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-xs font-medium shadow text-white ${getStatusColor(
                  Number(existingSeg?.estatus_Id ?? "0"),
                )}`}
              >
                {existingSeg?.estatus}
              </span>
              <span className="text-sm text-semibold">
                ID: #{seguimientoData?.idEvento!.toString().padStart(4, "0")}
              </span>
            </CardTitle>
            <div className="flex flex-wrap sm:items-center text-xs text-slate-500 mt-2 gap-1 sm:gap-1">
              <div className="flex items-center gap-1">
                <Clock size={12} />
                {seguimientoData?.fecha &&
                  format(new Date(seguimientoData.fecha), "dd MMM yyyy HH:mm", {
                    locale: es,
                  })}
              </div>
              <div className="flex items-center gap-1">
                <MapPin size={12} />
                {seguimientoData?.lugar}
              </div>
              <div className="flex items-center gap-1">
                <MapPin size={12} />
                {seguimientoData?.nombreEstado}
                {", "}
                {seguimientoData?.nombreMunicipio}
              </div>
              <div className="flex items-center gap-1">
                <Text size={12} />
                {seguimientoData?.observaciones}
              </div>
            </div>
          </CardHeader>
        </Card>

        {/* Formulario de seguimiento */}
        <form onSubmit={handleSubmit(onSubmit)}>
          <Card className="shadow-md">
            {serverError && (
              <p className="text-sm text-destructive w-full bg-destructive/10 p-3">
                {serverError}
              </p>
            )}
            <CardHeader>
              <CardTitle className="flex justify-between ">
                {isEditing ? "Editar Seguimiento" : "Nuevo Seguimiento"}
                {existingSeg?.estatus_Id}
                <div className="flex justify-end  gap-2">
                  <Button
                    type="button"
                    variant="secondary"
                    onClick={() => navigate(-1)}
                  >
                    <ArrowLeft className="h-4 w-4" />
                    Cancelar
                  </Button>
                  {existingSeg?.estatus_Id != "3" && (
                    <Button type="submit" disabled={isSaving}>
                      {isSaving ? (
                        <Loader className="h-4 w-4 animate-spin" />
                      ) : (
                        <Save className="h-4 w-4" />
                      )}
                      {isEditing ? "Actualizar" : "Guardar"}
                    </Button>
                  )}
                </div>
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-6">
              <div className="flex items-center gap-2 mt-2">
                <div className="flex-1 space-y-1">
                  <Label className="text-sm">Estatus</Label>
                  <div className=" bg-secondary rounded-md p-4">
                    <Controller
                      name="estatus_id"
                      control={control}
                      render={({ field }) => (
                        <Combobox
                          className="h-10"
                          items={estatusItems ?? []}
                          defaultSelected={field.value || "1"}
                          placeholder="Selecciona un estatus..."
                          onValueChange={(value) => field.onChange(value)}
                        />
                      )}
                    />
                  </div>
                  {errors.estatus_id && (
                    <p className="text-sm text-destructive">
                      {errors.estatus_id.message}
                    </p>
                  )}
                </div>
              </div>
              {/* Textareas apilados */}
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label htmlFor="resultados">Proyecto / Donación:</Label>
                  <Input
                    type="text"
                    placeholder="Nombre del proyecto o Donación"
                    {...register("proyectoDonacion")}
                  />
                  {errors.resultados && (
                    <p className="text-sm text-destructive">
                      {errors.resultados.message}
                    </p>
                  )}
                </div>
                <div className="space-y-2">
                  <Label htmlFor="acuerdos">Acuerdos</Label>
                  <Textarea
                    id="acuerdos"
                    placeholder="Escribe los acuerdos..."
                    {...register("acuerdos")}
                    rows={3}
                  />
                  {errors.acuerdos && (
                    <p className="text-sm text-destructive">
                      {errors.acuerdos.message}
                    </p>
                  )}
                </div>
                <div className="space-y-2">
                  <Label htmlFor="resultados">Resultados</Label>
                  <Textarea
                    id="resultados"
                    placeholder="Escribe los resultados..."
                    {...register("resultados")}
                    rows={3}
                  />
                  {errors.resultados && (
                    <p className="text-sm text-destructive">
                      {errors.resultados.message}
                    </p>
                  )}
                </div>
                <div className="space-y-2">
                  <Label htmlFor="observaciones">
                    Cumplimiento de Objetivos
                  </Label>
                  <Textarea
                    id="observaciones"
                    placeholder="Cumplimiento de Objetivos SI/NO/Parcialmente"
                    {...register("observaciones")}
                    rows={3}
                  />
                  <Label htmlFor="observaciones">
                    Aspecto a Mejorar para Fututos Eventos
                  </Label>
                  <Textarea
                    id="mejoras"
                    placeholder="Aspecto a Mejorar para Fututos Eventos"
                    {...register("mejoras")}
                    rows={3}
                  />
                </div>
              </div>

              {/* Grid: Apoyos */}
              <div className="flex items-center">
                <HandHelping className="h-6 w-6 mr-2 text-teal-600" />
                <h2 className="text-xl font-bold">Apoyos</h2>
              </div>
              <div className="space-y-3">
                <div className="flex flex-col sm:flex-row gap-2 items-end">
                  <div className="flex-1 space-y-1">
                    <Label className="text-xs">Tipo de Apoyo</Label>
                    <Combobox
                      items={apoyoItems}
                      defaultSelected={selectedApoyo}
                      placeholder="Seleccionar tipo de apoyo..."
                      onValueChange={setSelectedApoyo}
                    />
                  </div>
                  <div className="w-20 space-y-1">
                    <Label className="text-xs">Hombres</Label>
                    <Input
                      type="number"
                      min={0}
                      value={hombres}
                      onChange={(e) => setHombres(Number(e.target.value))}
                    />
                  </div>
                  <div className="w-20 space-y-1">
                    <Label className="text-xs">Mujeres</Label>
                    <Input
                      type="number"
                      min={0}
                      value={mujeres}
                      onChange={(e) => setMujeres(Number(e.target.value))}
                    />
                  </div>
                  <div className="w-20 space-y-1">
                    <Label className="text-xs">NB</Label>
                    <Input
                      type="number"
                      min={0}
                      value={otros}
                      onChange={(e) => setOtros(Number(e.target.value))}
                    />
                  </div>
                  <div className="w-20 space-y-1">
                    <Label className="text-xs">Total</Label>
                    <Input
                      type="number"
                      value={hombres + mujeres + otros}
                      disabled
                    />
                  </div>
                  <Button
                    type="button"
                    size="sm"
                    onClick={agregarApoyo}
                    disabled={!selectedApoyo}
                  >
                    <Plus className="h-4 w-4" />
                  </Button>
                </div>

                {apoyos.length > 0 && (
                  <div className="border rounded-md overflow-hidden">
                    <table className="w-full text-sm">
                      <thead className="bg-muted">
                        <tr>
                          <th className="text-left p-2 font-medium">#</th>
                          <th className="text-left p-2 font-medium">
                            Tipo de Apoyo
                          </th>
                          <th className="text-center p-2 font-medium">
                            Hombres
                          </th>
                          <th className="text-center p-2 font-medium">
                            Mujeres
                          </th>
                          <th className="text-center p-2 font-medium">NB</th>
                          <th className="text-center p-2 font-medium">Total</th>
                          <th className="text-right p-2 font-medium">
                            Acciones
                          </th>
                        </tr>
                      </thead>
                      <tbody>
                        {apoyos.map((item, index) => (
                          <tr key={item.id} className="border-t">
                            <td className="p-2">{index + 1}</td>
                            <td className="p-2">{item.nombre}</td>
                            <td className="p-2 text-center">{item.hombres}</td>
                            <td className="p-2 text-center">{item.mujeres}</td>
                            <td className="p-2 text-center">{item.otros}</td>
                            <td className="p-2 text-center font-medium">
                              {item.hombres + item.mujeres + item.otros}
                            </td>
                            <td className="p-2 text-right">
                              <Button
                                type="button"
                                variant="ghost"
                                size="icon"
                                onClick={() => eliminarApoyo(item.id)}
                                className="h-7 w-7 text-destructive hover:text-destructive"
                              >
                                <Trash2 className="h-4 w-4" />
                              </Button>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </div>

              {/* Grid: Personas */}
              <div className="flex items-center">
                <Users className="h-6 w-6 mr-2 text-teal-600" />
                <h2 className="text-xl font-bold">Personas</h2>
              </div>
              <div className="space-y-3">
                <div className="flex flex-col sm:flex-row gap-2 items-end">
                  <div className="flex-1 space-y-1">
                    <Label className="text-xs">Tipo de Persona</Label>
                    <Combobox
                      items={personaItems}
                      defaultSelected={selectedPersona}
                      placeholder="Seleccionar tipo de persona..."
                      onValueChange={setSelectedPersona}
                    />
                  </div>
                  <Button
                    type="button"
                    size="sm"
                    onClick={agregarPersona}
                    disabled={!selectedPersona}
                  >
                    <Plus className="h-4 w-4" />
                  </Button>
                </div>

                {personas.length > 0 && (
                  <div className="border rounded-md overflow-hidden">
                    <table className="w-full text-sm">
                      <thead className="bg-muted">
                        <tr>
                          <th className="text-left p-2 font-medium">#</th>
                          <th className="text-left p-2 font-medium">
                            Tipo de Persona
                          </th>
                          <th className="text-right p-2 font-medium">
                            Acciones
                          </th>
                        </tr>
                      </thead>
                      <tbody>
                        {personas.map((item, index) => (
                          <tr key={item.idTipoPersona} className="border-t">
                            <td className="p-2">{index + 1}</td>
                            <td className="p-2">{item.nombreTipoPersona}</td>
                            <td className="p-2 text-right">
                              <Button
                                type="button"
                                variant="ghost"
                                size="icon"
                                onClick={() =>
                                  eliminarPersona(item.idTipoPersona)
                                }
                                className="h-7 w-7 text-destructive hover:text-destructive"
                              >
                                <Trash2 className="h-4 w-4" />
                              </Button>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </div>
              <div className="flex items-center ">
                <Paperclip className="h-6 w-6 mr-2 text-teal-600" />
                <h2 className="text-xl font-bold">Anexos</h2>
              </div>
              <div className="w-full mx-auto max-w-5xl">
                <input
                  type="file"
                  ref={fileInputRef}
                  onChange={handleFileChange}
                  accept="image/*"
                  className="hidden"
                />
                <div className="grid grid-cols-2 md:grid-cols-4 gap-4 md:gap-8">
                  {images.map((img, index) => (
                    <div key={index} className="group relative">
                      <div
                        className={`relative aspect-[9/16] w-full rounded-[2.5rem] overflow-hidden transition-all duration-500 shadow-sm
                  ${
                    img
                      ? "ring-4 ring-pink-500 ring-offset-4 cursor-pointer hover:scale-[1.02] hover:shadow-xl"
                      : "bg-white border-2 border-dashed border-gray-200 hover:border-pink-300"
                  }`}
                        onClick={(e) =>
                          img ? openPreview(img, e) : triggerFileInput(index)
                        }
                      >
                        {img ? (
                          <>
                            <img
                              src={img}
                              alt="Story content"
                              className="w-full h-full object-cover"
                            />
                            <div className="absolute inset-0 bg-black/40 opacity-0 group-hover:opacity-100 transition-opacity flex flex-col items-center justify-center gap-4">
                              <div className="bg-white/20 backdrop-blur-md p-3 rounded-full border border-white/30 text-white">
                                <Maximize2 size={24} />
                              </div>
                              <button
                                onClick={(e) => removeImage(index, e)}
                                className="text-white/90 hover:text-white text-[10px] font-black uppercase tracking-widest bg-red-600 px-4 py-2 rounded-xl"
                              >
                                Eliminar
                              </button>
                            </div>
                          </>
                        ) : (
                          <div className="w-full h-full flex flex-col items-center justify-center bg-gray-50/50 group-hover:bg-pink-50/30 transition-colors">
                            <div className="w-16 h-16 rounded-full bg-white shadow-md flex items-center justify-center mb-4 text-gray-300 group-hover:text-pink-500 group-hover:scale-110 transition-all cursor-pointer">
                              <Plus size={32} strokeWidth={2} />
                            </div>
                            <span className="text-[10px] font-black text-gray-400 uppercase tracking-widest">
                              Subir Imagen
                            </span>
                          </div>
                        )}
                      </div>
                      <div className="mt-4 flex flex-col items-center gap-1">
                        {img && (
                          <span className="text-[9px] text-green-500 font-bold uppercase tracking-widest flex items-center gap-1">
                            <CheckCircle2 size={10} /> Listo
                          </span>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              </div>
              {viewingImage &&
                createPortal(
                  <div
                    className="fixed inset-0 z-[100] flex items-center justify-center p-4"
                    onClick={() => setViewingImage(null)}
                  >
                    <div className="absolute inset-0 bg-black/95 backdrop-blur-md" />
                    <button className="absolute top-8 right-8 z-50 text-white/50 hover:text-white transition-colors">
                      <X size={40} />
                    </button>
                    <div
                      className="relative h-full max-h-[90vh] aspect-[9/16] bg-black rounded-3xl overflow-hidden shadow-2xl animate-in zoom-in-95 duration-300"
                      onClick={(e) => e.stopPropagation()}
                    >
                      <img
                        src={viewingImage}
                        alt="Expanded"
                        className="w-full h-full object-cover"
                      />
                    </div>
                  </div>,
                  document.body,
                )}

              {/* Botón Guardar / Actualizar */}
              <div className="flex justify-end pt-4 gap-2">
                <Button
                  type="button"
                  variant="secondary"
                  onClick={() => navigate(-1)}
                >
                  <ArrowLeft className="h-4 w-4" />
                  Cancelar
                </Button>
                {existingSeg?.estatus_Id != "3" && (
                  <Button type="submit" disabled={isSaving}>
                    {isSaving ? (
                      <Loader className="h-4 w-4 animate-spin" />
                    ) : (
                      <Save className="h-4 w-4" />
                    )}
                    {isEditing ? "Actualizar" : "Guardar"}
                  </Button>
                )}
              </div>
            </CardContent>
          </Card>
        </form>
      </div>
    </div>
  );
}
