import { Button } from "@/components/ui/button";
import {
  CalendarDays,
  CalendarRange,
  Clock,
  Plus,
  RefreshCcw,
} from "lucide-react";

import { EstatusChangeDialog } from "@/components/EstatusChangeDialog";
import { EventDialogImproved } from "@/components/EventDialogImproved";
import { EventListSkeleton } from "@/components/EventListSkeleton";
import { DialogReport } from "@/components/ui/dialog-report";
import EventSection from "@/features/dashboard/components/EventSection";
import StatsCard from "@/features/dashboard/components/StatsCard";
import { useEventData } from "@/features/dashboard/hooks/useEventData";
import { useEventDialogs } from "@/features/dashboard/hooks/useEventDialogs";
import { useEventSelection } from "@/features/dashboard/hooks/useEventSelection";
import {
  EVENT_SECTIONS_CONFIG,
  STATS_CONFIG,
} from "@/features/dashboard/utils/eventConstants";
import { getStatusColor } from "@/features/dashboard/utils/eventUtils";

const ICONS = {
  recent: CalendarDays,
  upcoming: Clock,
  twodays: CalendarRange,
} as const;

export default function Dashboard() {
  const {
    recentEvents,
    upcomingEvents,
    weekEvents,
    stats,
    isLoading,
    refetch,
  } = useEventData();

  const {
    selectedEvents,
    handleSelectEvent,
    handleSelectAllInSection,
    getAreAllSelectedInSection,
    clearSelection,
  } = useEventSelection();

  const {
    selectedEvent,
    isDialogOpen,
    isStatusDialogOpen,
    isBulkStatusDialogOpen,
    isReportDialogOpen,
    reportType,
    dia,
    selectedEventForStatus,
    handleNewEvent,
    handleEditEvent,
    handleOpenStatusDialog,
    handleOpenBulkStatusDialog,
    handleOpenReportDialog,
    setIsDialogOpen,
    setIsStatusDialogOpen,
    setIsBulkStatusDialogOpen,
    setIsReportDialogOpen,
  } = useEventDialogs();

  const handleEditEventById = (eventId: number) => {
    const allEvents = [...recentEvents, ...upcomingEvents, ...weekEvents];
    const event = allEvents.find((e) => e.idEvento === eventId);
    if (event) handleEditEvent(event);
  };

  const handleStatusChanged = () => {
    refetch();
    setIsStatusDialogOpen();
    clearSelection();
  };

  const handleBulkStatusChanged = () => {
    refetch();
    setIsBulkStatusDialogOpen();
    clearSelection();
  };

  const eventSectionsData = {
    recentEvents,
    upcomingEvents,
    weekEvents,
  };

  if (isLoading) {
    return (
      <div className="mx-auto p-4 space-y-6">
        <EventListSkeleton />;
      </div>
    );
  }

  return (
    <div className="mx-auto p-4 space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-3xl font-bold">Dashboard de Eventos</h1>
          <p className="text-muted-foreground">
            Gestiona tus eventos próximos ({stats.total} eventos)
          </p>
        </div>
        <div className="flex gap-2">
          {selectedEvents.size > 0 && (
            <Button onClick={handleOpenBulkStatusDialog} variant="outline">
              Cambiar Estatus ({selectedEvents.size})
            </Button>
          )}
          <Button onClick={handleNewEvent}>
            <Plus className="mr-2 h-4 w-4" />
            Nuevo Evento
          </Button>
          <Button onClick={() => refetch()} variant="outline" size="icon">
            <RefreshCcw className="h-4 w-4" />
          </Button>
        </div>
      </div>

      {/* Stats Cards */}
      <div className="grid gap-4 md:grid-cols-3">
        {STATS_CONFIG.map((config) => (
          <StatsCard
            key={config.key}
            title={config.title}
            value={stats[config.key]}
            icon={ICONS[config.key]}
            borderColor={config.borderColor}
            iconColor={config.iconColor}
            dia={config.dia}
            onOpenReport={handleOpenReportDialog}
          />
        ))}
      </div>

      {/* Event Sections */}
      <div className="grid gap-6 md:grid-cols-1">
        {EVENT_SECTIONS_CONFIG.map((section) => (
          <EventSection
            key={section.eventsKey}
            title={section.title}
            events={eventSectionsData[section.eventsKey]}
            count={stats[section.statsKey]}
            borderColor={section.borderColor}
            dia={section.dia}
            selectedEvents={selectedEvents}
            onSelectAll={handleSelectAllInSection}
            onSelectEvent={handleSelectEvent}
            onEditEvent={handleEditEventById}
            onStatusChange={handleOpenStatusDialog}
            getStatusColor={getStatusColor}
            isAllSelected={getAreAllSelectedInSection(
              eventSectionsData[section.eventsKey]
            )}
          />
        ))}
      </div>

      {/* Dialogs */}
      <EventDialogImproved
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={() => {}}
        event={selectedEvent}
      />

      <EstatusChangeDialog
        open={isStatusDialogOpen}
        onOpenChange={setIsStatusDialogOpen}
        selectedEvents={[selectedEventForStatus?.idEvento || 0]}
        onStatusChange={handleStatusChanged}
        currentStatus={0}
        eventTitle={selectedEventForStatus?.nombreEvento || ""}
      />

      <EstatusChangeDialog
        open={isBulkStatusDialogOpen}
        onOpenChange={setIsBulkStatusDialogOpen}
        currentStatus={selectedEventForStatus?.idEstatus || 0}
        selectedEvents={Array.from(selectedEvents).map((id) => id)}
        eventTitle={`${selectedEvents.size} evento${
          selectedEvents.size !== 1 ? "s" : ""
        } seleccionado${selectedEvents.size !== 1 ? "s" : ""}`}
        onStatusChange={handleBulkStatusChanged}
      />

      <DialogReport
        open={isReportDialogOpen}
        formato={reportType}
        Dia={dia}
        onOpenChange={setIsReportDialogOpen}
        title={`Descagar Reporte de ${dia}`}
        confirmText="Descargar"
        cancelText="Cancelar"
        variant="default"
      />
    </div>
  );
}
