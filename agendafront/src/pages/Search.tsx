import { type Event } from "@/types/EventoModel";
import { useEffect, useState } from "react";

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
  Search as SearchIcon,
  Trash,
} from "lucide-react";

import { agendaApi } from "@/api/agenda.api";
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
import { useLocationData } from "@/hooks/useLocationData";
import { cn } from "@/lib/utils";
import { useQuery } from "@tanstack/react-query";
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
  const { estados, municipios, funcionarios } = useLocationData(7);
  const [filteredEvents, setFilteredEvents] = useState<Event[]>([]);
  const [searchText, setSearchText] = useState("");
  const [startDate, setStartDate] = useState<Date | undefined>();
  const [endDate, setEndDate] = useState<Date | undefined>();
  const [selectedMunicipios, setSelectedMunicipios] = useState<string[]>([]);
  const [selectedEstado, setSelectedEstado] = useState<string>("7");
  const [selectedFuncionarios, setSelectedFuncionarios] = useState<string[]>(
    []
  );
  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [eventToDelete, setEventToDelete] = useState<string | null>(null);

  const [isReportDialogOpen, setIsReportDialogOpen] = useState(false);
  const [reporType, setReportType] = useState<FormatoReporte>("Word");
  const [dia, setDia] = useState<Dia>("Hoy");

  const eventos = useQuery<Event[]>({
    queryKey: ["eventos"],
    queryFn: async () => {
      const response = await agendaApi.get("/Eventos");
      return response.data;
    },
  });
  //setEvents(eventos.data || []);

  useEffect(() => {
    let filtered = [...(eventos.data || [])];

    // Filtrar por texto
    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(
        (event) =>
          event.nombre_evento.toLowerCase().includes(searchLower) ||
          event.lugar?.toLowerCase().includes(searchLower) ||
          event.fecha?.toLowerCase().includes(searchLower) ||
          event.nombre_contacto?.toLowerCase().includes(searchLower) ||
          event.observaciones?.toLowerCase().includes(searchLower)
      );
    }

    // Filtrar por estado
    if (selectedEstado && selectedEstado !== "7") {
      filtered = filtered.filter(
        (event) => event.idEstado?.toString() === selectedEstado
      );
    }

    // Filtrar por municipios
    if (selectedMunicipios.length > 0) {
      filtered = filtered.filter((event) =>
        selectedMunicipios.includes(event.idMpio?.toString() || "")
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
  }, [
    searchText,
    startDate,
    endDate,
    selectedMunicipios,
    selectedEstado,
    eventos.data,
  ]);

  const handleDeleteEvent = async () => {
    if (!eventToDelete) return;

    setIsDeleteDialogOpen(false);
    setEventToDelete(null);
  };

  const confirmDelete = (eventId: string) => {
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
  };

  const handledOpenDialogReport = (tipo: FormatoReporte, dia: Dia) => {
    setReportType(tipo);
    setDia(dia);
    setIsReportDialogOpen(true);
  };

  return (
    <div className="p-6 space-y-4">
      <div>
        <h1 className="text-3xl font-bold">Buscar Eventos</h1>
        <p className="text-muted-foreground">
          Encuentra eventos por texto o rango de fechas
        </p>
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
                      !startDate && "text-muted-foreground"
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
                      !endDate && "text-muted-foreground"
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
                  value: f.id_funcionario.toString(),
                  label: f.nombre_funcionario || "",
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
          <div className="flex flex-col lg:flex-row lg:items-center gap-4">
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
            <div className="space-y-3">
              {filteredEvents.map((event) => {
                const start = new Date(event.fecha);
                const end = new Date(event.fin);
                return (
                  <div
                    key={event.id_evento}
                    className="flex flex-col md:flex-row items-center p-3 hover:bg-slate-50 border border-slate-300 rounded-lg transition-colors group"
                  >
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
                        {event.nombre_evento}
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
                          {event.municipio}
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
                          confirmDelete(event.id_evento?.toString() || "")
                        }
                      >
                        <Trash className="h-4 w-4" />
                      </Button>
                    </div>
                  </div>
                );
              })}
            </div>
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
    </div>
  );
}
