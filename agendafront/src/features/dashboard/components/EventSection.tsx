import { Card, CardContent, CardHeader } from "@/components/ui/card";
import { Checkbox } from "@/components/ui/checkbox";
import { type Event } from "@/types/EventoModel";
import EventCard from "./EventCard";

interface EventSectionProps {
  title: string;
  events: Event[];
  count: number;
  borderColor: string;
  selectedEvents: Set<number>;
  onSelectAll: (events: Event[], checked: boolean) => void;
  onSelectEvent: (eventId: number, checked: boolean) => void;
  onEditEvent: (eventId: number) => void;
  onStatusChange: (event: Event) => void;
  getStatusColor: (status: number) => string;
  isAllSelected: boolean;
}

export default function EventSection({
  title,
  events,
  count,
  borderColor,
  selectedEvents,
  onSelectAll,
  onSelectEvent,
  onEditEvent,
  onStatusChange,
  getStatusColor,
  isAllSelected,
}: EventSectionProps) {
  const handleSelectAllChange = (checked: boolean | "indeterminate") => {
    if (typeof checked === "boolean") {
      onSelectAll(events, checked);
    }
  };

  return (
    <Card className={`shadow-md gap-1 ${borderColor}`}>
      <CardHeader className="pb-3">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <Checkbox
              checked={isAllSelected}
              onCheckedChange={handleSelectAllChange}
              disabled={events.length === 0}
            />
            <h3 className="font-semibold">{title}</h3>
            <span className="text-sm text-muted-foreground">({count})</span>
          </div>
        </div>
      </CardHeader>
      <CardContent className="space-y-2">
        {events.length === 0 ? (
          <p className="text-sm text-muted-foreground text-center py-4">
            No hay eventos programados
          </p>
        ) : (
          events.map((event) => (
            <EventCard
              key={event.idEvento}
              event={event}
              isSelected={selectedEvents.has(event.idEvento!)}
              onSelect={onSelectEvent}
              onEdit={onEditEvent}
              onStatusChange={onStatusChange}
              getStatusColor={getStatusColor}
            />
          ))
        )}
      </CardContent>
    </Card>
  );
}
