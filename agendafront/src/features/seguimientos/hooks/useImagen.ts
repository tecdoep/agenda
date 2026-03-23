import { agendaApi } from "@/api/agenda.api";
import { useCallback } from "react";

export function useImagen(idEvento: string) {
  const fetchImages = useCallback(
    async (imagenes: string[]) => {
      const loadedImages: (string | null)[] = [null, null, null, null];
      await Promise.all(
        imagenes.map(async (nombre: string, index: number) => {
          if (index < 4 && nombre) {
            try {
              const response = await agendaApi.get(
                `/eventos/${idEvento}/Seguimiento/${nombre}`,
                {
                  responseType: "blob",
                },
              );
              const img = response.data;
              loadedImages[index] = URL.createObjectURL(img);
            } catch {
              // Si falla la carga, dejar como null
            }
          }
        }),
      );
      return loadedImages;
    },
    [idEvento],
  );

  return { fetchImages };
}
