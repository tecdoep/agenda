import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import type { Dia, FormatoReporte } from "@/components/ui/dialog-report";
import { addDays, format } from "date-fns";
import { es } from "date-fns/locale";
import {
  FileImage,
  FileSpreadsheet,
  FileText,
  type LucideIcon,
} from "lucide-react";

const DIA_VALUES = ["Hoy", "Mañana", "En Dos Días", "Semana", "Mes"] as const;
interface StatsCardProps {
  title: string;
  value: number;
  icon: LucideIcon;
  borderColor: string;
  iconColor?: string;
  onOpenReport: (formato: FormatoReporte, dia: Dia) => void;
  dia: number;
}

export default function StatsCard({
  title,
  value,
  icon: Icon,
  borderColor,
  iconColor = "text-primary",
  dia,
  onOpenReport,
}: StatsCardProps) {
  return (
    <Card className={`shadow-md ${borderColor}`}>
      <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
        <CardTitle className="text-sm font-medium">{title}</CardTitle>
        <span className="text-sm text-gray-500">
          {format(addDays(new Date(), dia), "dd MMM", { locale: es })}
        </span>
        <Icon className={`h-5 w-5 ${iconColor}`} />
      </CardHeader>
      <CardContent className="flex flex-row justify-between gap-4">
        <div>
          <div className="text-2xl font-bold">{value}</div>
          <p className="text-xs text-muted-foreground">
            {value === 1 ? "evento" : "eventos"}
          </p>
        </div>
        <div className="flex gap-1">
          <Button
            variant="outline"
            size="sm"
            onClick={() => onOpenReport("Word", DIA_VALUES[dia])}
            title="Descargar Word"
          >
            <FileText className="h-4 w-4" />
            Word
          </Button>
          <Button
            variant="outline"
            size="sm"
            onClick={() => onOpenReport("Excel", DIA_VALUES[dia])}
            title="Descargar Excel"
          >
            <FileSpreadsheet className="h-4 w-4" />
            Excel
          </Button>
          <Button
            variant="outline"
            size="sm"
            onClick={() => onOpenReport("PDF", DIA_VALUES[dia])}
            title="Descargar PDF"
          >
            <FileImage className="h-4 w-4" />
            PDF
          </Button>
        </div>
      </CardContent>
    </Card>
  );
}
