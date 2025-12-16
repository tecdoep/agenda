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
import { Button } from "@/components/ui/button";
import {
  DialogReport,
  type Dia,
  type FormatoReporte,
} from "@/components/ui/dialog-report";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { type Event } from "@/types/EventoModel";
import esLocale from "@fullcalendar/core/locales/es";
import dayGridPlugin from "@fullcalendar/daygrid";
import interactionPlugin from "@fullcalendar/interaction";
import listPlugin from "@fullcalendar/list";
import FullCalendar from "@fullcalendar/react";
import timeGridPlugin from "@fullcalendar/timegrid";
import { useQuery } from "@tanstack/react-query";
import { Download, Plus } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

export default function CalendarPage() {
  const eventos = useQuery<Event[]>({
    queryKey: ["eventos"],
    queryFn: async () => {
      const response = await agendaApi.get("/Eventos");
      return response.data;
    },
  });
  //const navigate = useNavigate();
  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [eventToDelete, setEventToDelete] = useState<string | null>(null);
  const [selectedDate, setSelectedDate] = useState<Date | null>(null);
  const [isReportDialogOpen, setIsReportDialogOpen] = useState(false);
  const [reporType, setReportType] = useState<FormatoReporte>("Word");
  const [dia, setDia] = useState<Dia>("Hoy");

  const calendarEvents =
    eventos.data?.map((event) => ({
      id: event.id_evento?.toString() || "",
      title: event.nombre_evento,
      start: event.fecha,
      end: event.fin,
      backgroundColor: event.color || "#3B82F6",
      borderColor: event.color || "#3B82F6",
      extendedProps: {
        lugar: event.lugar,
        funcionario: event.funcionario,
      },
    })) || [];

  const handleDeleteEvent = async () => {
    if (!eventToDelete) return;
    eventos.refetch();
    toast.success("Evento eliminado exitosamente");
    setIsDeleteDialogOpen(false);
    setEventToDelete(null);
  };

  /*
  const confirmDelete = (eventId: string) => {
    setEventToDelete(eventId);
    setIsDeleteDialogOpen(true);
  };
  */

  const handleEditEvent = (eventId: string) => {
    const event = eventos.data?.find((e) => e.id_evento === +eventId);
    if (event) {
      setSelectedEvent(event);
      setIsDialogOpen(true);
    }
  };

  const handleNewEvent = (date?: Date) => {
    setSelectedEvent(null);
    console.log(date);
    setSelectedDate(date || null);
    setIsDialogOpen(true);
  };

  const handleEventClick = (clickInfo: any) => {
    const eventId = clickInfo.event.id;
    handleEditEvent(eventId);
  };

  const handleDateClick = (arg: any) => {
    handleNewEvent(arg.date);
  };

  const openModalReport = (dia: Dia, formato: FormatoReporte) => {
    setReportType(formato);
    setDia(dia);
    setIsReportDialogOpen(true);
    //const response = await agendaApi.get(`/Eventos/Reporte/${type}`);
  };

  return (
    <div className="p-6 space-y-6">
      <div className="flex flex-col md:flex-row lg:items-center gap-4">
        <div className="flex-1">
          <div className="flex  flex-row lg:items-center gap-4">
            <div className="flex-1">
              <h1 className="text-3xl font-bold">Calendario</h1>
              <p className="text-muted-foreground">Gestiona tus eventos</p>
            </div>
            <div className="flex items-center md:mr-6">
              <Button
                onClick={() => handleNewEvent()}
                className="shadow-md py-5 ml-6"
              >
                <Plus className="h-5 w-5" />
                Nuevo Evento
              </Button>
            </div>
          </div>
        </div>
        <div className="flex-2 items-center gap-3">
          <div className="flex justify-center gap-4">
            <DropdownMenu>
              <DropdownMenuTrigger asChild className="p-2 md:p-4">
                <Button variant="outline" size="lg">
                  <Download className="h-5 w-5" />
                  Mes
                </Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent align="end">
                <DropdownMenuItem
                  onClick={() => openModalReport("Mes", "Word")}
                >
                  Word
                </DropdownMenuItem>
                <DropdownMenuItem
                  onClick={() => openModalReport("Mes", "Excel")}
                >
                  Excel
                </DropdownMenuItem>
                <DropdownMenuItem onClick={() => openModalReport("Mes", "PDF")}>
                  PDF
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>

            <DropdownMenu>
              <DropdownMenuTrigger asChild className="p-2 md:p-4">
                <Button variant="outline" size="lg">
                  <Download className="h-5 w-5" />
                  Semana
                </Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent align="end">
                <DropdownMenuItem
                  onClick={() => openModalReport("Semana", "Word")}
                >
                  Word
                </DropdownMenuItem>
                <DropdownMenuItem
                  onClick={() => openModalReport("Semana", "Excel")}
                >
                  Excel
                </DropdownMenuItem>
                <DropdownMenuItem
                  onClick={() => openModalReport("Semana", "PDF")}
                >
                  PDF
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>

            <DropdownMenu>
              <DropdownMenuTrigger asChild className="p-2 md:p-4">
                <Button variant="outline" size="lg">
                  <Download className="h-5 w-5" />
                  Día
                </Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent align="end">
                <DropdownMenuItem
                  onClick={() => openModalReport("Hoy", "Word")}
                >
                  Word
                </DropdownMenuItem>
                <DropdownMenuItem
                  onClick={() => openModalReport("Hoy", "Excel")}
                >
                  Excel
                </DropdownMenuItem>
                <DropdownMenuItem onClick={() => openModalReport("Hoy", "PDF")}>
                  PDF
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>
          </div>
        </div>
      </div>

      <div className="bg-card rounded-lg shadow-lg p-6">
        <FullCalendar
          plugins={[
            dayGridPlugin,
            timeGridPlugin,
            interactionPlugin,
            listPlugin,
          ]}
          initialView="dayGridMonth"
          locale={esLocale}
          headerToolbar={{
            left: "prev,next today",
            center: "title",
            right: "dayGridMonth,timeGridWeek,timeGridDay,listWeek,listDay",
          }}
          events={calendarEvents}
          editable={true}
          selectable={true}
          selectMirror={true}
          dayMaxEvents={true}
          eventClick={handleEventClick}
          dateClick={handleDateClick}
          height="auto"
          buttonText={{
            today: "Hoy",
            month: "Mes",
            week: "Semana",
            day: "Día",
          }}
          eventContent={(eventInfo) => (
            <div className="p-1 truncate text-xs bg-gray-500/60 text-white ">
              <div className="font-medium">{eventInfo.event.title}</div>
              {eventInfo.event.extendedProps.lugar && (
                <div className="text-[10px] opacity-80">
                  📍 {eventInfo.event.extendedProps.lugar}
                </div>
              )}
            </div>
          )}
        />
      </div>

      <EventDialogImproved
        open={isDialogOpen}
        onOpenChange={(open) => {
          setIsDialogOpen(open);
          if (!open) {
            setSelectedEvent(null);
            setSelectedDate(null);
          }
        }}
        event={selectedEvent}
        date={selectedDate}
        onSuccess={eventos.refetch}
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
              Eliminar
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>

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
