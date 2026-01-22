import { TIPOEVENTO, type Event } from "@/types/EventoModel";
import { useContext, useEffect, useState } from "react";

import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { format } from "date-fns";
import { es } from "date-fns/locale";
import {
  Calendar as CalendarIcon,
  Clock,
  Edit,
  FileImage,
  FileSpreadsheet,
  FileText,
  MapPin,
  RefreshCcw,
  Search as SearchIcon,
  Trash,
} from "lucide-react";

import { agendaApi } from "@/api/agenda.api";
import { EstatusChangeDialog } from "@/components/EstatusChangeDialog";
import { EventDialogImproved } from "@/components/EventDialogImproved";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { Calendar } from "@/components/ui/calendar";
import { Checkbox } from "@/components/ui/checkbox";
import { Combobox } from "@/components/ui/combobox";
import {
  DialogReport,
  type Dia,
  type FormatoReporte,
} from "@/components/ui/dialog-report";
import { Label } from "@/components/ui/label";
import { MultiSelectCombobox } from "@/components/ui/multi-select-combobox";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "@/components/ui/popover";
import AuthContext from "@/context/AuthContext";
import { useLocationData } from "@/hooks/useLocationData";
import { cn } from "@/lib/utils";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
const monthNames = [
  "Enero",
  "Febrero",
  "Marzo",
  "Abril",
  "Mayo",
  "Junio",
  "Julio",
  "Agosto",
  "Septiembre",
  "Octubre",
  "Noviembre",
  "Diciembre",
];

export default function Search() {
  const queryClient = useQueryClient();
  const { estados, municipios, funcionarios } = useLocationData(7);
  const [filteredEvents, setFilteredEvents] = useState<Event[]>([]);
  const [searchText, setSearchText] = useState("");
  const [startDate, setStartDate] = useState<Date | undefined>();
  const [endDate, setEndDate] = useState<Date | undefined>();
  const [selectedMunicipios, setSelectedMunicipios] = useState<string[]>([]);
  const [selectedEstado, setSelectedEstado] = useState<string>("7");
  const [selectedFuncionarios, setSelectedFuncionarios] = useState<string[]>(
    [],
  );
  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isBulkStatusDialogOpen, setIsBulkStatusDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [eventToDelete, setEventToDelete] = useState<string | null>(null);
  const [selectedEvents, setSelectedEvents] = useState<Set<number>>(new Set());
  const [selectedEventForStatus, setSelectedEventForStatus] =
    useState<Event | null>(null);
  const [isStatusDialogOpen, setIsStatusDialogOpen] = useState(false);

  const [isReportDialogOpen, setIsReportDialogOpen] = useState(false);
  const [reporType, setReportType] = useState<FormatoReporte>("Word");
  const [dia, setDia] = useState<Dia>("Hoy");
  const { claims } = useContext(AuthContext);
  const userId = claims?.find((c) => c.key === "id")?.value;

  const { data: eventos, refetch } = useQuery<Event[]>({
    queryKey: ["eventos", userId],
    queryFn: async () => {
      const response = await agendaApi.get("/Eventos");
      return response.data;
    },
    enabled: !!userId,
  });
  //setEvents(eventos.data || []);

  useEffect(() => {
    let filtered = [...(eventos || [])];

    // Filtrar por texto
    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(
        (event) =>
          event.nombreEvento.toLowerCase().includes(searchLower) ||
          event.lugar?.toLowerCase().includes(searchLower) ||
          event.fecha?.toLowerCase().includes(searchLower) ||
          event.nombreContacto?.toLowerCase().includes(searchLower) ||
          event.observaciones?.toLowerCase().includes(searchLower),
      );
    }

    // Filtrar por estado
    if (selectedEstado && selectedEstado !== "7") {
      filtered = filtered.filter(
        (event) => event.idEstado?.toString() === selectedEstado,
      );
    }

    // Filtrar por municipios

    if (selectedMunicipios.length > 0) {
      filtered = filtered.filter((event) =>
        selectedMunicipios.includes(event.idMunicipio?.toString()),
      );
    }

    // Filtrar por funcionarios
    if (selectedFuncionarios.length > 0) {
      filtered = filtered.filter((event) =>
        selectedFuncionarios.includes(event.idFuncionario?.toString() || ""),
      );
    }

    // Filtrar por rango de fechas
    if (startDate) {
      filtered = filtered.filter((event) => new Date(event.fecha) >= startDate);
    }

    if (endDate) {
      const endOfDay = new Date(endDate);
      endOfDay.setHours(23, 59, 59, 999);
      filtered = filtered.filter((event) => new Date(event.fecha) <= endOfDay);
    }

    setFilteredEvents(filtered);
    setSelectedEvents(new Set());
  }, [
    searchText,
    startDate,
    endDate,
    selectedMunicipios,
    selectedEstado,
    selectedFuncionarios,
    eventos,
  ]);

  const handleDeleteEvent = async () => {
    if (!eventToDelete) return;

    try {
      const response = await agendaApi.delete(`/Eventos/${eventToDelete}`);
      if (!response.data.success) {
        toast.error(
          "Ocurrio un error al eliminar el evento: " + response.data.error,
        );
        return;
      }

      queryClient.setQueryData<Event[]>(["eventos", userId], (oldData) => {
        if (!oldData) return [];
        return oldData.filter((evt) => evt.idEvento !== Number(eventToDelete));
      });

      queryClient.setQueryData<Event[]>(
        ["eventosproximos", userId],
        (oldData) => {
          if (!oldData) return [];
          return oldData.filter(
            (evt) => evt.idEvento !== Number(eventToDelete),
          );
        },
      );

      toast.success("Evento eliminado exitosamente");
      setIsDeleteDialogOpen(false);
      setEventToDelete(null);
    } catch (error) {
      toast.error("Error al eliminar el evento");
      console.error("Error al eliminar:", error);
    }
  };

  const confirmDelete = async (eventId: string) => {
    setEventToDelete(eventId);
    setIsDeleteDialogOpen(true);
  };

  const handleEditEvent = (event: Event) => {
    setSelectedEvent(event);
    setIsDialogOpen(true);
  };

  const clearFilters = () => {
    setSearchText("");
    setStartDate(undefined);
    setEndDate(undefined);
    setSelectedMunicipios([]);
    setSelectedEstado("7");
    setSelectedFuncionarios([]);
    setSelectedEvents(new Set());
  };

  const handledOpenDialogReport = (tipo: FormatoReporte, dia: Dia) => {
    setReportType(tipo);
    setDia(dia);
    setIsReportDialogOpen(true);
  };

  const handleSelectEvent = (eventId: number, checked: boolean) => {
    const newSelected = new Set(selectedEvents);
    if (checked) {
      newSelected.add(eventId);
    } else {
      newSelected.delete(eventId);
    }
    setSelectedEvents(newSelected);
  };

  const getAreAllSelectedInSection = (events: Event[]) => {
    if (events.length === 0) return false;
    return events.every((e) => selectedEvents.has(e.idEvento!));
  };

  const handleSelectAllInSection = (events: Event[], checked: boolean) => {
    const newSelected = new Set(selectedEvents);
    if (checked) {
      events.forEach((e) => newSelected.add(e.idEvento!));
    } else {
      events.forEach((e) => newSelected.delete(e.idEvento!));
    }
    setSelectedEvents(newSelected);
  };

  const handleOpenStatusDialog = (event: Event) => {
    setSelectedEventForStatus(event);
    setIsStatusDialogOpen(true);
  };
  const getStatusColor = (status: number) => {
    switch (status) {
      case 1:
        return "bg-yellow-500";
      case 2:
        return "bg-blue-500";
      case 3:
        return "bg-green-500";
      default:
        return "bg-gray-500";
    }
  };

  return (
    <div className="p-6 space-y-4">
      <div>
        <h1 className="text-3xl font-bold">Buscar Eventos</h1>
        <p className="text-muted-foreground">
          Encuentra eventos por texto o rango de fechas
        </p>
        {eventos?.length}
      </div>

      <Card className="shadow-md">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <SearchIcon className="h-5 w-5 text-primary" />
            Filtros de Búsqueda
          </CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="gap-4  grid md:grid-cols-3">
            <div className="space-y-2">
              <Label className="text-sm font-medium">Buscar por texto</Label>
              <div className="relative">
                <SearchIcon className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                <Input
                  placeholder="Buscar en título, descripción, ubicación o categoría..."
                  value={searchText}
                  onChange={(e) => setSearchText(e.target.value)}
                  className="pl-10"
                />
              </div>
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Desde</Label>
              <Popover>
                <PopoverTrigger asChild>
                  <Button
                    variant="outline"
                    className={cn(
                      "w-full justify-start text-left font-normal",
                      !startDate && "text-muted-foreground",
                    )}
                  >
                    <CalendarIcon className="mr-2 h-4 w-4" />
                    {startDate
                      ? format(startDate, "PPP", { locale: es })
                      : "Seleccionar fecha"}
                  </Button>
                </PopoverTrigger>
                <PopoverContent className="w-auto p-0" align="start">
                  <Calendar
                    mode="single"
                    selected={startDate}
                    onSelect={setStartDate}
                    initialFocus
                    className="pointer-events-auto"
                  />
                </PopoverContent>
              </Popover>
            </div>

            <div className="space-y-2">
              <Label className="text-sm font-medium">Hasta</Label>
              <Popover>
                <PopoverTrigger asChild>
                  <Button
                    variant="outline"
                    className={cn(
                      "w-full justify-start text-left font-normal",
                      !endDate && "text-muted-foreground",
                    )}
                  >
                    <CalendarIcon className="mr-2 h-4 w-4" />
                    {endDate
                      ? format(endDate, "PPP", { locale: es })
                      : "Seleccionar fecha"}
                  </Button>
                </PopoverTrigger>
                <PopoverContent className="w-auto p-0" align="start">
                  <Calendar
                    mode="single"
                    selected={endDate}
                    onSelect={setEndDate}
                    initialFocus
                    className="pointer-events-auto"
                  />
                </PopoverContent>
              </Popover>
            </div>
          </div>

          <div className="grid gap-4 md:grid-cols-3">
            <div className="space-y-2">
              <Label className="text-sm font-medium">Estado</Label>
              <Combobox
                className="h-10"
                items={estados.map((e) => ({
                  value: e.idEstado.toString(),
                  label: e.estado,
                }))}
                defaultSelected={selectedEstado}
                placeholder="Selecciona un estado..."
                onValueChange={(value) => {
                  setSelectedEstado(value);
                  // Limpiar municipios cuando cambie el estado
                  setSelectedMunicipios([]);
                }}
              />
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Municipios</Label>
              <MultiSelectCombobox
                className="h-10"
                options={municipios.map((f) => ({
                  value: f.idMpio.toString(),
                  label: f.municipio || "",
                }))}
                placeholder="Buscar y seleccionar municipios..."
                searchPlaceholder="Escribir para buscar..."
                showBadges={false}
                maxLabels={5}
                selectAll={true}
                value={selectedMunicipios}
                onChange={setSelectedMunicipios}
              />
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Responsable</Label>
              <MultiSelectCombobox
                className="h-10"
                options={funcionarios.map((f) => ({
                  value: f.idFuncionario.toString(),
                  label: f.nombreFuncionario || "",
                }))}
                placeholder="Buscar y seleccionar funcionarios..."
                searchPlaceholder="Escribir para buscar..."
                showBadges={false}
                maxLabels={5}
                selectAll={true}
                value={selectedFuncionarios}
                onChange={setSelectedFuncionarios}
              />
            </div>
          </div>
          <Button variant="outline" onClick={clearFilters} className="w-full">
            Limpiar filtros
          </Button>
        </CardContent>
      </Card>

      <Card className="shadow-md">
        <CardHeader>
          <div className="flex flex-col lg:flex-row lg:items-center gap-3">
            <div className="flex-1">
              <CardTitle>Resultados</CardTitle>
              <CardDescription>
                {filteredEvents.length}{" "}
                {filteredEvents.length === 1
                  ? "evento encontrado"
                  : "eventos encontrados"}
              </CardDescription>
            </div>
            <div className="flex items-center justify-center gap-3 ">
              <Button
                size="sm"
                variant="outline"
                onClick={() => handledOpenDialogReport("Word", "Mañana")}
              >
                <FileText className="h-4 w-4 mr-1" />
                Word
              </Button>
              <Button
                size="sm"
                variant="outline"
                onClick={() => handledOpenDialogReport("Excel", "Mañana")}
              >
                <FileSpreadsheet className="h-4 w-4 mr-1" />
                Excel
              </Button>
              <Button
                size="sm"
                variant="outline"
                onClick={() => handledOpenDialogReport("PDF", "Mañana")}
              >
                <FileImage className="h-4 w-4 mr-1" />
                PDF
              </Button>
            </div>
          </div>
        </CardHeader>
        <CardContent>
          {filteredEvents.length === 0 ? (
            <div className="text-center py-12 text-muted-foreground">
              <SearchIcon className="h-12 w-12 mx-auto mb-4 opacity-20" />
              <p>No se encontraron eventos con los filtros seleccionados</p>
            </div>
          ) : (
            <>
              <div className="flex items-center justify-between pb-2 border-b mb-5">
                <div className="flex items-center gap-2">
                  <Checkbox
                    id="select-all-events"
                    className="shrink-0 h-5 w-5"
                    checked={getAreAllSelectedInSection(filteredEvents)}
                    onCheckedChange={(checked) =>
                      handleSelectAllInSection(
                        filteredEvents,
                        checked as boolean,
                      )
                    }
                  />
                  <label
                    htmlFor="select-all-events"
                    className="text-xs font-medium cursor-pointer text-muted-foreground"
                  >
                    Marcar Todos
                  </label>
                </div>
                {filteredEvents.some((e) =>
                  selectedEvents.has(e.idEvento!),
                ) && (
                  <Button
                    onClick={() => setIsBulkStatusDialogOpen(true)}
                    variant="outline"
                    size="sm"
                    className="h-7 text-xs"
                  >
                    <RefreshCcw className="h-3 w-3 mr-1" />
                    Cambiar Estatus
                  </Button>
                )}
              </div>
              <div className="space-y-3">
                {filteredEvents.map((event) => {
                  const start = new Date(event.fecha);
                  const end = new Date(event.fin);
                  return (
                    <div
                      key={event.idEvento}
                      className="flex flex-col md:flex-row items-center p-3 hover:bg-slate-50 border border-slate-300 rounded-lg transition-colors group "
                    >
                      {event.tipoEvento !== TIPOEVENTO.compartido && (
                        <Checkbox
                          checked={selectedEvents.has(event.idEvento!)}
                          onCheckedChange={(checked) =>
                            handleSelectEvent(
                              event.idEvento!,
                              checked as boolean,
                            )
                          }
                          className="shrink-0 h-5 w-5 "
                        />
                      )}
                      <div className="mr-2 text-center min-w-[60px]">
                        <div className="text-xs text-slate-600 font-bold uppercase">
                          {monthNames[start.getMonth()].substring(0, 3)}
                        </div>
                        <div className="text-xl font-bold text-pink-600">
                          {start.getDate()}
                        </div>
                        <div className="text-sm">{start.getFullYear()}</div>
                      </div>
                      <div className="flex-1 md:border-l border-slate-200 md:pl-4">
                        <h4 className="font-semibold text-slate-800 md:text-lg text-sm group-hover:text-emerald-500 transition-colors">
                          {event.nombreEvento}
                        </h4>
                        <div className="flex flex-wrap gap-4 mt-1 text-sm text-slate-500">
                          <span className="flex items-center">
                            <Clock size={14} className="mr-1" />{" "}
                            {start.getHours()}:
                            {start.getMinutes().toString().padStart(2, "0")} -{" "}
                            {end.getHours()}:
                            {end.getMinutes().toString().padStart(2, "0")}
                          </span>
                          <span className="flex items-center">
                            <MapPin size={14} className="mr-1" /> {event.lugar}
                          </span>
                          <span className="flex items-center">
                            <MapPin size={14} className="mr-1" />
                            {event.nombreMunicipio}
                          </span>
                        </div>
                        <div className="mt-2 pt-2 border-t border-slate-100 flex justify-start items-center">
                          <span
                            className={`inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-xs font-medium text-white ${getStatusColor(
                              event.idEstatus,
                            )}`}
                          >
                            {event.estatus}
                          </span>
                          <span className="text-xs text-slate-400 ml-3">
                            ID: #{event.idEvento!.toString().padStart(4, "0")}
                          </span>
                        </div>
                      </div>
                      <div className="text-right flex gap-4 mt-4 md:mt-0 ">
                        <Button
                          variant="default"
                          size="icon"
                          onClick={() => handleEditEvent(event)}
                        >
                          <Edit className="h-4 w-4" />
                        </Button>
                        <Button
                          variant="destructive"
                          size="icon"
                          className="hover:bg-destructive/10 hover:text-destructive"
                          onClick={() =>
                            confirmDelete(event.idEvento?.toString() || "")
                          }
                        >
                          <Trash className="h-4 w-4" />
                        </Button>
                        {event.tipoEvento !== TIPOEVENTO.compartido && (
                          <Button
                            variant="ghost"
                            size="icon"
                            className="shrink-0"
                            onClick={() => handleOpenStatusDialog(event)}
                            title="Cambiar estatus"
                          >
                            <RefreshCcw className="h-4 w-4" />
                          </Button>
                        )}
                      </div>
                    </div>
                  );
                })}
              </div>
            </>
          )}
        </CardContent>
      </Card>

      <EventDialogImproved
        open={isDialogOpen}
        onOpenChange={(open) => {
          setIsDialogOpen(open);
          if (!open) setSelectedEvent(null);
        }}
        event={selectedEvent}
        onSuccess={() => {}}
      />

      <AlertDialog
        open={isDeleteDialogOpen}
        onOpenChange={setIsDeleteDialogOpen}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>¿Eliminar evento?</AlertDialogTitle>
            <AlertDialogDescription>
              Esta acción no se puede deshacer. El evento será eliminado
              permanentemente.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancelar</AlertDialogCancel>
            <AlertDialogAction
              onClick={handleDeleteEvent}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              Si, Eliminar
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
      <DialogReport
        open={isReportDialogOpen}
        formato={reporType}
        paramsDialog={{
          search: searchText,
          municipios: selectedMunicipios,
          funcionario: selectedFuncionarios,
          finicio: startDate,
          ffin: endDate,
        }}
        onOpenChange={(open) => setIsReportDialogOpen(open)}
        title={`Descagar Reporte de ${dia}`}
        confirmText="Descargar"
        cancelText="Cancelar"
        variant="default"
      />
      <EstatusChangeDialog
        open={isStatusDialogOpen}
        onOpenChange={setIsStatusDialogOpen}
        selectedEvents={[selectedEventForStatus?.idEvento || 0]}
        currentStatus={selectedEventForStatus?.idEstatus || 0}
        eventTitle={selectedEventForStatus?.nombreEvento || ""}
        onStatusChange={() => {
          setIsStatusDialogOpen(false);
          refetch();
        }}
      />

      <EstatusChangeDialog
        open={isBulkStatusDialogOpen}
        onOpenChange={setIsBulkStatusDialogOpen}
        currentStatus={selectedEventForStatus?.idEstatus || 0}
        selectedEvents={Array.from(selectedEvents).map((id) => id)}
        eventTitle={`${selectedEvents.size} evento${
          selectedEvents.size !== 1 ? "s" : ""
        } seleccionado${selectedEvents.size !== 1 ? "s" : ""}`}
        onStatusChange={() => {
          setIsBulkStatusDialogOpen(false);
          setSelectedEvents(new Set());
          refetch();
        }}
      />
    </div>
  );
}
