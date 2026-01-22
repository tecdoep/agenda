import type { Dia, FormatoReporte } from "@/components/ui/dialog-report";
import { type Event } from "@/types/EventoModel";
import { useCallback, useState } from "react";

export function useEventDialogs() {
  const [selectedEvent, setSelectedEvent] = useState<Event | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isStatusDialogOpen, setIsStatusDialogOpen] = useState(false);
  const [isBulkStatusDialogOpen, setIsBulkStatusDialogOpen] = useState(false);
  const [isReportDialogOpen, setIsReportDialogOpen] = useState(false);
  const [reportType, setReportType] = useState<FormatoReporte>("Word");
  const [dia, setDia] = useState<Dia>("Hoy");
  const [selectedEventForStatus, setSelectedEventForStatus] =
    useState<Event | null>(null);

  const handleNewEvent = useCallback(() => {
    setSelectedEvent(null);
    setIsDialogOpen(true);
  }, []);

  const handleEditEvent = useCallback((event: Event) => {
    setSelectedEvent(event);
    setIsDialogOpen(true);
  }, []);

  const handleOpenStatusDialog = useCallback((event: Event) => {
    setSelectedEventForStatus(event);
    setIsStatusDialogOpen(true);
  }, []);

  const handleOpenBulkStatusDialog = useCallback(() => {
    setIsBulkStatusDialogOpen(true);
  }, []);

  const handleOpenReportDialog = useCallback(
    (tipo: FormatoReporte, diaSeleccionado: Dia) => {
      setReportType(tipo);
      setDia(diaSeleccionado);
      setIsReportDialogOpen(true);
    },
    []
  );

  const closeEventDialog = useCallback(() => {
    setIsDialogOpen(false);
  }, []);

  const closeStatusDialog = useCallback(() => {
    setIsStatusDialogOpen(false);
  }, []);

  const closeBulkStatusDialog = useCallback(() => {
    setIsBulkStatusDialogOpen(false);
  }, []);

  const closeReportDialog = useCallback(() => {
    setIsReportDialogOpen(false);
  }, []);

  return {
    // Estado
    selectedEvent,
    isDialogOpen,
    isStatusDialogOpen,
    isBulkStatusDialogOpen,
    isReportDialogOpen,
    reportType,
    dia,
    selectedEventForStatus,

    // Handlers
    handleNewEvent,
    handleEditEvent,
    handleOpenStatusDialog,
    handleOpenBulkStatusDialog,
    handleOpenReportDialog,

    // Setters
    setIsDialogOpen: closeEventDialog,
    setIsStatusDialogOpen: closeStatusDialog,
    setIsBulkStatusDialogOpen: closeBulkStatusDialog,
    setIsReportDialogOpen: closeReportDialog,
  };
}
