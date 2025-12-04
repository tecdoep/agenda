import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Download } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

export type FormatoReporte = "Word" | "Excel" | "PDF";
export type Dia = "Hoy" | "Mañana" | "En Dos Días" | "Semana" | "Mes";

const EnumDays = {
  Today: 0,
  Tomorrow: 1,
  TwoDays: 2,
} as const;

export type EnumDays = (typeof EnumDays)[keyof typeof EnumDays];

const TipoReporteList = [
  { id: "0", value: "Reporte de Bitácora" },
  { id: "1", value: "Reporte de Agenda" },
  { id: "2", value: "Reporte General" },
];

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

interface ConfirmDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title?: string;
  Dia?: Dia;
  description?: string;
  cancelText?: string;
  confirmText?: string;
  formato: FormatoReporte;
  paramsDialog?: {
    search?: string;
    municipios?: string[];
    funcionario?: string[];
    finicio?: Date;
    ffin?: Date;
  };
  variant?:
    | "default"
    | "destructive"
    | "outline"
    | "secondary"
    | "ghost"
    | "link";
  onCancel?: () => void;
  onSuccess?: () => void;
}

export function DialogReport({
  open,
  onOpenChange,
  title = "¿Reporte a generar?",
  description = "",
  cancelText = "Cancelar",
  confirmText = "Descargar",
  variant = "default",
  onCancel,
  onSuccess,
  Dia,
  formato,
  paramsDialog,
}: ConfirmDialogProps) {
  const [tipoReporteSelected, setTipoReporteSelected] = useState(0);
  const [loading, setLoading] = useState(false);

  const handleCancel = () => {
    onCancel?.();
    onOpenChange(false);
  };

  const handleConfirm = async () => {
    setLoading(true);
    try {
      const params = {
        period:
          Dia === "Hoy"
            ? 0
            : Dia === "Mañana"
            ? 1
            : Dia === "En Dos Días"
            ? 2
            : Dia === "Semana"
            ? 3
            : Dia === "Mes"
            ? 4
            : null,

        format: formato === "Word" ? 0 : formato === "Excel" ? 1 : 2,
        tipoReporte: Number(tipoReporteSelected),
        search: paramsDialog?.search,
        municipios: paramsDialog?.municipios,
        From: paramsDialog?.finicio,
        To: paramsDialog?.ffin,
      };

      const response = await agendaApi.post("/reportes", params, {
        responseType: "blob",
      });

      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement("a");
      link.href = url;

      const fileName = `${TipoReporteList[tipoReporteSelected].value.replace(
        /\s+/g,
        "_"
      )}_${Dia ?? formato}_${
        new Date().toISOString().split("T")[0]
      }.${getFileExtension(formato)}`;
      link.download = fileName;

      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);

      window.URL.revokeObjectURL(url);
      onOpenChange(false);
      onSuccess?.();
      toast.success(`Reporte ${formato} descargado exitosamente`);
    } catch (error) {
      console.error("Error al descargar el reporte:", error);
      toast.error("Error al descargar el reporte. Intenta nuevamente.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          {description && <DialogDescription>{description}</DialogDescription>}
        </DialogHeader>
        <div className="flex flex-col gap-3 py-4">
          <p className="text-sm text-muted-foreground text-center mb-2">
            Selecciona el tipo de reporte que deseas generar:
          </p>
          {TipoReporteList.map((item) => (
            <Button
              key={item.id}
              type="button"
              variant={tipoReporteSelected === +item.id ? "default" : "outline"}
              className={`w-full justify-start h-12 transition-all ${
                tipoReporteSelected === +item.id
                  ? "ring-2 ring-primary/20 scale-[1.02]"
                  : "hover:scale-[1.01]"
              }`}
              onClick={() => setTipoReporteSelected(+item.id)}
            >
              {item.value}
            </Button>
          ))}
        </div>

        <DialogFooter className="flex-col sm:flex-row gap-2 pt-4 border-t">
          <Button
            type="button"
            variant="outline"
            onClick={handleCancel}
            disabled={loading}
            className="w-full sm:w-auto"
          >
            {cancelText}
          </Button>
          <Button
            type="button"
            variant={variant}
            onClick={handleConfirm}
            disabled={loading}
            className="w-full sm:w-auto min-w-[120px]"
          >
            {loading ? (
              <>
                <Download className="h-4 w-4 mr-2 animate-bounce" />
                Descargando...
              </>
            ) : (
              <>
                <Download className="h-4 w-4 mr-2" />
                {confirmText} {formato}
              </>
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
