import { agendaApi } from "@/api/agenda.api";
import { EstatusChangeDialog } from "@/components/EstatusChangeDialog";
import { EventDialogImproved } from "@/components/EventDialogImproved";
import { EventListSkeleton } from "@/components/EventListSkeleton";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Checkbox } from "@/components/ui/checkbox";
import {
  DialogReport,
  type Dia,
  type FormatoReporte,
} from "@/components/ui/dialog-report";
import { TIPOEVENTO, type Event } from "@/types/EventoModel";
import { useQuery } from "@tanstack/react-query";
import { addDays, format } from "date-fns";
import { es } from "date-fns/locale";
import {
  Calendar,
  Clock,
  FileImage,
  FileSpreadsheet,
  FileText,
  MapPin,
  Plus,
  RefreshCcw,
} from "lucide-react";
import { useMemo, useState } from "react";

export default function Dashboard() {
  const {
    data: eventos,
    isLoading,
    refetch,
  } = useQuery<Event[]>({
    queryKey: ["eventosproximos"],
    queryFn: async () => {
      const response = await agendaApi.get("/Eventos/TodayAndTwoDays");
      return response.data;
    },
  });

  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isStatusDialogOpen, setIsStatusDialogOpen] = useState(false);
  const [isBulkStatusDialogOpen, setIsBulkStatusDialogOpen] = useState(false);
  const [isReportDialogOpen, setIsReportDialogOpen] = useState(false);
  const [reporType, setReportType] = useState<FormatoReporte>("Word");
  const [dia, setDia] = useState<Dia>("Hoy");
  const [selectedEvents, setSelectedEvents] = useState<Set<number>>(new Set());
  const [selectedEventForStatus, setSelectedEventForStatus] =
    useState<Event | null>(null);

  const { recentEvents, upcomingEvents, weekEvents, stats } = useMemo(() => {
    if (!eventos) {
      return {
        recentEvents: [],
        upcomingEvents: [],
        weekEvents: [],
        stats: { total: 0, recent: 0, upcoming: 0, twodays: 0 },
      };
    }

    const recent = eventos.filter((event) => event.dia === 0);
    const upcoming = eventos.filter((event) => event.dia === 1);
    const week = eventos.filter((event) => event.dia === 2);

    return {
      recentEvents: recent,
      upcomingEvents: upcoming,
      weekEvents: week,
      stats: {
        total: eventos.length,
        recent: recent.length,
        upcoming: upcoming.length,
        twodays: week.length,
      },
    };
  }, [eventos]); // Solo se recalcula cuando 'data' cambia

  const handleNewEvent = () => {
    setSelectedEvent(null);
    setIsDialogOpen(true);
  };

  const handleEditEvent = (eventId: number) => {
    const evento = eventos?.find((e) => e.idEvento === eventId);
    if (!evento) return;
    setSelectedEvent(evento);
    setIsDialogOpen(true);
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

  const EventCard = ({ event }: { event: Event }) => (
    <div className="flex items-center gap-1">
      {event.tipoEvento !== TIPOEVENTO.compartido && (
        <Checkbox
          checked={selectedEvents.has(event.idEvento!)}
          onCheckedChange={(checked) =>
            handleSelectEvent(event.idEvento!, checked as boolean)
          }
          className="shrink-0"
        />
      )}
      <div
        onClick={() => handleEditEvent(event.idEvento!)}
        className="flex items-center gap-3 p-2 rounded-lg hover:bg-muted/50 transition-colors cursor-pointer"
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
              <Clock size={12} className="mr-1" />
              {format(new Date(event.fecha), "HH:mm", { locale: es })}
            </div>
            <div className="flex items-center gap-1">
              <MapPin size={12} className="mr-1" /> {event?.lugar}
            </div>
            <div className="flex items-center gap-1">
              <MapPin size={12} className="mr-1" /> {event?.nombreMunicipio}
            </div>

            {event.tipoEvento === TIPOEVENTO.compartido && (
              <div className="flex items-center gap-1">
                <FileSpreadsheet size={12} className="mr-1" />
                Compartido por {event?.nombreFuncionario}
              </div>
            )}
          </div>
          <div className="mt-2 pt-2 border-t border-slate-100 flex justify-between items-center">
            <span
              className={`inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-xs font-medium text-white ${getStatusColor(
                event.idEstatus
              )}`}
            >
              {event.estatus}
            </span>
            <span className="text-xs text-slate-400">
              ID: #{event.idEvento!.toString().padStart(4, "0")}
            </span>
          </div>
        </div>
      </div>
      {event.tipoEvento !== TIPOEVENTO.compartido && (
        <Button
          variant="ghost"
          size="sm"
          onClick={() => handleOpenStatusDialog(event)}
          className="shrink-0"
          title="Cambiar estatus"
        >
          <RefreshCcw className="h-4 w-4" />
        </Button>
      )}
    </div>
  );

  return (
    <div className="p-6 space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold">Dashboard</h1>
          <p className="text-muted-foreground">Resumen de Reuniones</p>
        </div>
        <Button onClick={handleNewEvent} className="shadow-md py-5">
          <Plus className="h-8 w-8 " />
          Nuevo Evento
        </Button>
      </div>

      {isLoading ? (
        <EventListSkeleton />
      ) : (
        <>
          <div className="grid gap-4 md:grid-cols-3">
            <Card className="shadow-md border-t-4 border-t-accent">
              <CardHeader>
                <div className="flex flex-wrap items-center justify-between">
                  <CardTitle className="text-lg">Reuniones de Hoy</CardTitle>
                  <span className="text-sm text-gray-500">
                    {format(new Date(), "dd MMM", { locale: es })}
                  </span>
                  <Clock className="h-5 w-5 text-accent" />
                </div>
              </CardHeader>
              <CardContent className="flex flex-col gap-4">
                <p className="text-4xl font-bold text-accent">{stats.recent}</p>
                <div className="flex-1 flex justify-center gap-2 flex-wrap">
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handledOpenDialogReport("Word", "Hoy")}
                  >
                    <FileText className="h-4 w-4 " />
                    Word
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handledOpenDialogReport("Excel", "Hoy")}
                  >
                    <FileSpreadsheet className="h-4 w-4" />
                    Excel
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handledOpenDialogReport("PDF", "Hoy")}
                  >
                    <FileImage className="h-4 w-4" />
                    PDF
                  </Button>
                </div>
              </CardContent>
            </Card>

            <Card className="shadow-md border-t-4 border-t-primary">
              <CardHeader>
                <div className="flex flex-wrap items-center justify-between">
                  <CardTitle className="text-lg">Reuniones de Mañana</CardTitle>
                  <span className="text-sm text-gray-500">
                    {format(addDays(new Date(), 1), "dd MMM", { locale: es })}
                  </span>
                  <Clock className="h-5 w-5 text-pink-500" />
                </div>
              </CardHeader>
              <CardContent className="flex flex-col gap-4">
                <p className="text-4xl font-bold text-blue-500">
                  {stats.upcoming}
                </p>
                <div className="flex-1 flex justify-center gap-2 flex-wrap">
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handledOpenDialogReport("Word", "Mañana")}
                  >
                    <FileText className="h-4 w-4" />
                    Word
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handledOpenDialogReport("Excel", "Mañana")}
                  >
                    <FileSpreadsheet className="h-4 w-4" />
                    Excel
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handledOpenDialogReport("PDF", "Mañana")}
                  >
                    <FileImage className="h-4 w-4" />
                    PDF
                  </Button>
                </div>
              </CardContent>
            </Card>

            <Card className="shadow-md border-t-4 border-t-blue-500">
              <CardHeader>
                <div className="flex flex-wrap items-center justify-between">
                  <CardTitle className="text-lg">Reuniones en 2 dias</CardTitle>
                  <span className="text-sm text-gray-500">
                    {format(addDays(new Date(), 2), "dd MMM", { locale: es })}
                  </span>
                  <Clock className="h-5 w-5 text-blue-500" />
                </div>
              </CardHeader>
              <CardContent className="flex flex-col gap-4">
                <p className="text-4xl font-bold text-blue-500">
                  {stats.twodays}
                </p>
                <div className="flex-1 flex justify-center gap-2 flex-wrap">
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() =>
                      handledOpenDialogReport("Word", "En Dos Días")
                    }
                  >
                    <FileText className="h-4 w-4" />
                    Word
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() =>
                      handledOpenDialogReport("Excel", "En Dos Días")
                    }
                  >
                    <FileSpreadsheet className="h-4 w-4" />
                    Excel
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() =>
                      handledOpenDialogReport("PDF", "En Dos Días")
                    }
                  >
                    <FileImage className="h-4 w-4" />
                    PDF
                  </Button>
                </div>
              </CardContent>
            </Card>
          </div>

          <div className="grid gap-6 md:grid-cols-3">
            <Card className="shadow-md gap-1 border-l-4 border-l-accent">
              <CardHeader className="pb-3">
                <div className="flex items-center gap-4">
                  <Clock className="h-5 w-5 text-accent" />
                  <CardTitle className="text-lg">Reuniones de Hoy</CardTitle>
                  <span className="text-sm text-gray-500">
                    {format(new Date(), "dd MMM", { locale: es })}
                  </span>
                </div>
                <CardDescription>Eventos para hoy</CardDescription>
              </CardHeader>
              <CardContent className="space-y-2">
                {recentEvents.length > 0 && (
                  <div className="flex items-center justify-between pb-2 border-b mb-2">
                    <div className="flex items-center gap-2">
                      <Checkbox
                        id="select-all-recents"
                        checked={getAreAllSelectedInSection(recentEvents)}
                        onCheckedChange={(checked) =>
                          handleSelectAllInSection(
                            recentEvents,
                            checked as boolean
                          )
                        }
                      />
                      <label
                        htmlFor="select-all-recents"
                        className="text-xs font-medium cursor-pointer text-muted-foreground"
                      >
                        Marcar Todos
                      </label>
                    </div>
                    {recentEvents.some((e) =>
                      selectedEvents.has(e.idEvento!)
                    ) && (
                      <Button
                        variant="outline"
                        size="sm"
                        onClick={() => setIsBulkStatusDialogOpen(true)}
                        className="h-7 text-xs"
                      >
                        <RefreshCcw className="h-3 w-3 mr-1" />
                        Cambiar Estatus
                      </Button>
                    )}
                  </div>
                )}
                {recentEvents.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">
                    No hay reuniones recientes
                  </p>
                ) : (
                  recentEvents.map((event) => (
                    <EventCard key={event.idEvento} event={event} />
                  ))
                )}
              </CardContent>
            </Card>

            <Card className="shadow-md gap-1 border-l-4 border-l-primary">
              <CardHeader className="pb-3">
                <div className="flex items-center gap-4">
                  <Calendar className="h-5 w-5 text-primary" />
                  <CardTitle className="text-lg">Reuniones de mañana</CardTitle>
                  <span className="text-sm text-gray-500">
                    {format(addDays(new Date(), 1), "dd MMM", { locale: es })}
                  </span>
                </div>
                <CardDescription>Eventos para manana</CardDescription>
              </CardHeader>
              <CardContent className="space-y-2">
                {upcomingEvents.length > 0 && (
                  <div className="flex items-center justify-between pb-2 border-b mb-2">
                    <div className="flex items-center gap-2">
                      <Checkbox
                        id="select-all-upcomings"
                        checked={getAreAllSelectedInSection(upcomingEvents)}
                        onCheckedChange={(checked) =>
                          handleSelectAllInSection(
                            upcomingEvents,
                            checked as boolean
                          )
                        }
                      />
                      <label
                        htmlFor="select-all-upcomings"
                        className="text-xs font-medium cursor-pointer text-muted-foreground"
                      >
                        Marcar Todos
                      </label>
                    </div>
                    {upcomingEvents.some((e) =>
                      selectedEvents.has(e.idEvento!)
                    ) && (
                      <Button
                        variant="outline"
                        size="sm"
                        onClick={() => setIsBulkStatusDialogOpen(true)}
                        className="h-7 text-xs"
                      >
                        <RefreshCcw className="h-3 w-3 mr-1" />
                        Cambiar Estatus
                      </Button>
                    )}
                  </div>
                )}
                {upcomingEvents.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">
                    No hay eventos próximos
                  </p>
                ) : (
                  upcomingEvents.map((event) => (
                    <EventCard key={event.idEvento} event={event} />
                  ))
                )}
              </CardContent>
            </Card>

            <Card className="shadow-md border-l-4 border-l-blue-500">
              <CardHeader className="pb-3">
                <div className="flex items-center gap-4">
                  <Calendar className="h-5 w-5 text-blue-500" />
                  <CardTitle className="text-lg">Reuniones en 2 dias</CardTitle>
                  <span className="text-sm text-gray-500">
                    {format(addDays(new Date(), 2), "dd MMM", { locale: es })}
                  </span>
                </div>
                <CardDescription>
                  Eventos para los próximos 2 dias
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-2">
                {weekEvents.length > 0 && (
                  <div className="flex items-center justify-between pb-2 border-b mb-2">
                    <div className="flex items-center gap-2">
                      <Checkbox
                        id="select-all-next-week"
                        checked={getAreAllSelectedInSection(weekEvents)}
                        onCheckedChange={(checked) =>
                          handleSelectAllInSection(
                            weekEvents,
                            checked as boolean
                          )
                        }
                      />
                      <label
                        htmlFor="select-all-next-week"
                        className="text-xs font-medium cursor-pointer text-muted-foreground"
                      >
                        Marcar Todos
                      </label>
                    </div>
                    {weekEvents.some((e) =>
                      selectedEvents.has(e.idEvento!)
                    ) && (
                      <Button
                        variant="outline"
                        size="sm"
                        onClick={() => setIsBulkStatusDialogOpen(true)}
                        className="h-7 text-xs"
                      >
                        <RefreshCcw className="h-3 w-3 mr-1" />
                        Cambiar Estatus
                      </Button>
                    )}
                  </div>
                )}
                {weekEvents.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">
                    No hay eventos en 2 dias
                  </p>
                ) : (
                  weekEvents.map((event) => (
                    <EventCard key={event.idEvento} event={event} />
                  ))
                )}
              </CardContent>
            </Card>
          </div>
        </>
      )}

      <EventDialogImproved
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={refetch}
        event={selectedEvent}
      />
      <DialogReport
        open={isReportDialogOpen}
        formato={reporType}
        Dia={dia}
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
        onStatusChange={refetch}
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
          refetch();
          setSelectedEvents(new Set());
        }}
      />
    </div>
  );
}
