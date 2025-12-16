import { agendaApi } from "@/api/agenda.api";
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
import {
  DialogReport,
  type Dia,
  type FormatoReporte,
} from "@/components/ui/dialog-report";
import { type Event } from "@/types/EventoModel";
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
  //const navigate = useNavigate();
  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isReportDialogOpen, setIsReportDialogOpen] = useState(false);
  const [reporType, setReportType] = useState<FormatoReporte>("Word");
  const [dia, setDia] = useState<Dia>("Hoy");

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
    const evento = eventos?.find((e) => e.id_evento === eventId);
    if (!evento) return;
    setSelectedEvent(evento);
    setIsDialogOpen(true);
  };

  const handledOpenDialogReport = (tipo: FormatoReporte, dia: Dia) => {
    setReportType(tipo);
    setDia(dia);
    setIsReportDialogOpen(true);
  };

  const EventCard = ({ event }: { event: Event }) => (
    <div
      onClick={() => handleEditEvent(event.id_evento!)}
      className="flex items-center gap-3 p-3 rounded-lg hover:bg-muted/50 transition-colors cursor-pointer"
    >
      <div
        className="h-16 w-1 rounded-full"
        style={{ backgroundColor: event?.color || "#3B82F6" }}
      />
      <div className="flex-1 min-w-0">
        <p className="font-medium text-sm text-justify">
          {event?.nombre_evento}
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
            <MapPin size={12} className="mr-1" /> {event?.municipio}
          </div>
        </div>
      </div>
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
            {/* Cards de estadísticas *
            <Card className="shadow-md border-t-4 border-t-primary">
              <CardHeader>
                <div className="flex flex-wrap items-center justify-between">
                  <CardTitle className="text-lg">Total de Reuniones</CardTitle>
                  <Calendar className="h-5 w-5 text-primary" />
                </div>
              </CardHeader>
              <CardContent>
                <p className="text-4xl font-bold text-primary">{stats.total}</p>
              </CardContent>
            </Card>
            */}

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
            <Card className="shadow-md border-l-4 border-l-accent">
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
                {recentEvents.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">
                    No hay reuniones recientes
                  </p>
                ) : (
                  recentEvents.map((event) => (
                    <EventCard key={event.id_evento} event={event} />
                  ))
                )}
              </CardContent>
            </Card>

            <Card className="shadow-md border-l-4 border-l-primary">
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
                {upcomingEvents.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">
                    No hay eventos próximos
                  </p>
                ) : (
                  upcomingEvents.map((event) => (
                    <EventCard key={event.id_evento} event={event} />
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
                {weekEvents.length === 0 ? (
                  <p className="text-sm text-muted-foreground text-center py-4">
                    No hay eventos en 2 dias
                  </p>
                ) : (
                  weekEvents.map((event) => (
                    <EventCard key={event.id_evento} event={event} />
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
    </div>
  );
}
