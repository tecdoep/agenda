import { type Event } from "@/types/EventoModel";
import { useCallback, useState } from "react";

export function useEventSelection() {
  const [selectedEvents, setSelectedEvents] = useState<Set<number>>(new Set());

  const handleSelectEvent = useCallback((eventId: number, checked: boolean) => {
    setSelectedEvents((prev) => {
      const newSelected = new Set(prev);
      if (checked) {
        newSelected.add(eventId);
      } else {
        newSelected.delete(eventId);
      }
      return newSelected;
    });
  }, []);

  const handleSelectAllInSection = useCallback(
    (events: Event[], checked: boolean) => {
      setSelectedEvents((prev) => {
        const newSelected = new Set(prev);
        if (checked) {
          events.forEach((e) => newSelected.add(e.idEvento!));
        } else {
          events.forEach((e) => newSelected.delete(e.idEvento!));
        }
        return newSelected;
      });
    },
    []
  );

  const getAreAllSelectedInSection = useCallback(
    (events: Event[]) => {
      if (events.length === 0) return false;
      return events.every((e) => selectedEvents.has(e.idEvento!));
    },
    [selectedEvents]
  );

  const clearSelection = useCallback(() => {
    setSelectedEvents(new Set());
  }, []);

  return {
    selectedEvents,
    handleSelectEvent,
    handleSelectAllInSection,
    getAreAllSelectedInSection,
    clearSelection,
  };
}
