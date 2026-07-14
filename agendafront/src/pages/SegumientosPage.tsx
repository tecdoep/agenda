import { EventDialogImproved } from "@/components/EventDialogImproved";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { CardSkeleton } from "@/components/ui/CardSkeleton";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";

import { agendaApi } from "@/api/agenda.api";
import {
  Breadcrumb,
  BreadcrumbItem,
  BreadcrumbList,
  BreadcrumbPage,
} from "@/components/ui/breadcrumb";
import type { FormatoReporte } from "@/components/ui/dialog-report";
import EventCard from "@/features/seguimientos/components/EventCard";
import { useSeguimientoData } from "@/features/seguimientos/hooks/useSeguimientoData";
import { type Event } from "@/types/EventoModel";
import { ArrowDownToLine, ArrowRightToLine, ArrowUpToLine } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

export default function SeguimientosPage() {
  const [activeTab, setActiveTab] = useState("asignados");
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const { asiganados, proceso, finalizados, isLoading } = useSeguimientoData();

  const onSelectEvent = (event: Event) => {
    setSelectedEvent(event);
    setIsDialogOpen(true);
  };

  const getFileExtension = (formato: FormatoReporte): string => {
    switch (formato) {
      case "Word":
        return "docx";
      case "Excel":
        return "xlsx";
      case "PDF":
        return "pdf";
      default:
        return "pdf";
    }
  };

  const onDownloadFicha = async (evento: Event, formato: FormatoReporte) => {
    setSelectedEvent(evento);
    const idEvento = evento.idEvento?.toString() || "";
    try {
      const response = await agendaApi.get(
        `/Reportes/evento/${idEvento}&format=${formato === "Word" ? 0 : formato === "Excel" ? 1 : 2}`,
        {
          responseType: "blob",
        },
      );

      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement("a");
      link.href = url;

      const fileName = `Ficha_de_seguimiento_${idEvento}_${new Date().toISOString().split("T")[0]}.${getFileExtension(formato)}`;
      link.download = fileName;

      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);

      window.URL.revokeObjectURL(url);
      toast.success(`Reporte ${formato} descargado exitosamente`);
    } catch (error) {
      console.error(error);
      toast.error("Error al descargar el reporte");
    } finally {
      setSelectedEvent(null);
    }
  };

  return (
    <div className="mx-auto p-4 space-y-6">
      <Breadcrumb>
        <BreadcrumbList>
          <BreadcrumbItem>
            <BreadcrumbPage>Seguimientos</BreadcrumbPage>
          </BreadcrumbItem>
        </BreadcrumbList>
      </Breadcrumb>
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-3xl font-bold">Seguimiento de Eventos</h1>
          <p className="text-muted-foreground">
            Aquí puedes realizar el seguimiento de los eventos.
          </p>
        </div>
      </div>
      <div className="flex-1 overflow-y-auto min-h-0 pl-4 pr-4">
        <Card className="shadow-md">
          <CardHeader>
            <div className="flex flex-col lg:flex-row lg:items-center gap-3">
              <div className="flex-1">
                <CardTitle>Resultados</CardTitle>
                <CardDescription></CardDescription>
              </div>
            </div>
          </CardHeader>
          <CardContent>
            <Tabs
              value={activeTab}
              onValueChange={setActiveTab}
              defaultValue="asignados"
              className="w-full mt-0"
            >
              <TabsList className="grid w-full grid-cols-3 h-12 bg-slate-300">
                <TabsTrigger
                  value="asignados"
                  className="flex items-center gap-2 text-xs sm:text-sm h-10"
                >
                  <ArrowDownToLine className="h-4 w-4" />
                  <span className="truncate">Asignados</span>
                </TabsTrigger>
                <TabsTrigger
                  value="procesados"
                  className="flex items-center gap-2 text-xs sm:text-sm h-10"
                >
                  <ArrowRightToLine className="h-4 w-4" />
                  <span className="truncate">En Proceso</span>
                </TabsTrigger>
                <TabsTrigger
                  value="finalizados"
                  className="flex items-center gap-2 text-xs sm:text-sm h-10"
                >
                  <ArrowUpToLine className="h-4 w-4" />
                  <span className="truncate">Finalizados</span>
                </TabsTrigger>
              </TabsList>

              <div className=" px-1 mt-2">
                {isLoading && <CardSkeleton columnas={1} filas={3} />}
                <TabsContent value="asignados" className="space-y-3 mt-0">
                  {asiganados.length === 0 ? (
                    <p className="text-sm text-muted-foreground text-center py-4">
                      No hay eventos programados
                    </p>
                  ) : (
                    asiganados.map((event) => (
                      <EventCard
                        key={event.idEvento}
                        event={event}
                        showDetails={onSelectEvent}
                        isActive={selectedEvent?.idEvento === event.idEvento}
                      />
                    ))
                  )}
                </TabsContent>
                <TabsContent value="procesados" className="space-y-3 mt-0">
                  {proceso.length === 0 ? (
                    <p className="text-sm text-muted-foreground text-center py-4">
                      No hay eventos programados
                    </p>
                  ) : (
                    proceso.map((event) => (
                      <EventCard
                        key={event.idEvento}
                        event={event}
                        showDetails={onSelectEvent}
                        isActive={selectedEvent?.idEvento === event.idEvento}
                        downloadFicha={onDownloadFicha}
                      />
                    ))
                  )}
                </TabsContent>
                <TabsContent value="finalizados" className="space-y-3 mt-0">
                  {finalizados.length === 0 ? (
                    <p className="text-sm text-muted-foreground text-center py-4">
                      No hay eventos programados
                    </p>
                  ) : (
                    finalizados.map((event) => (
                      <EventCard
                        key={event.idEvento}
                        event={event}
                        showDetails={onSelectEvent}
                        isActive={selectedEvent?.idEvento === event.idEvento}
                        downloadFicha={onDownloadFicha}
                      />
                    ))
                  )}
                </TabsContent>
              </div>
            </Tabs>
          </CardContent>
        </Card>
      </div>
      <EventDialogImproved
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={() => {}}
        event={selectedEvent}
        onlyView
      />
    </div>
  );
}
