import { agendaApi } from "@/api/agenda.api";
import type { SearchCriteria } from "@/types/EventoModel";
import { toast } from "sonner";

export function useExcelSeguimiento() {
  const getFile = async (search: SearchCriteria) => {
    try {
      const response = await agendaApi.post(
        `/Reportes/concentrado/seguimientos`,
        search,
        {
          responseType: "blob",
        },
      );

      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement("a");
      link.href = url;

      const fileName = `Reporte_de_seguimientos_${new Date().toISOString().split("T")[0]}.xlsx`;
      link.download = fileName;

      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);

      window.URL.revokeObjectURL(url);
      toast.success(`Reporte Excel descargado exitosamente`);
    } catch (error) {
      console.error(error);
      toast.error("Error al descargar el reporte");
    }
  };

  return { getFile };
}
