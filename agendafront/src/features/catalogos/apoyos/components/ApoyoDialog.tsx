import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import type { TipoApoyo } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader, RefreshCcw, Save, UserIcon } from "lucide-react";
import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";

interface ApoyoDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  tipoApoyo: TipoApoyo | undefined;
  onSuccess: () => void;
}

const apoyoSchema = z.object({
  nombre: z.string().min(1, "El nombre del apoyo es requerido"),
});

type ApoyoFormData = z.infer<typeof apoyoSchema>;

export function ApoyoDialog({
  open,
  onOpenChange,
  tipoApoyo,
  onSuccess,
}: ApoyoDialogProps) {
  const [errorServer, setErrorServer] = useState<string | null>(null);
  const queryClient = useQueryClient();

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<ApoyoFormData>({
    resolver: zodResolver(apoyoSchema),
    mode: "onChange",
    defaultValues: {
      nombre: "",
    },
  });

  useEffect(() => {
    if (open) {
      const formValues = {
        nombre: tipoApoyo?.nombre || "",
      };
      reset(formValues);
      setErrorServer(null);
    }
  }, [tipoApoyo, open, reset]);

  const mutation = useMutation({
    mutationFn: async (data: ApoyoFormData) => {
      if (tipoApoyo?.id) {
        return agendaApi.put(`/TipoApoyo/${tipoApoyo.id}`, data);
      }
      return agendaApi.post("/TipoApoyo", data);
    },
    onSuccess: (resp) => {
      if (!resp.data.success) {
        toast.error("Ocurrió un error al guardar el Apoyo");
        setErrorServer("Error al guardar el Apoyo");
        return;
      }
      queryClient.invalidateQueries({ queryKey: ["catalogo-tipo-apoyo"] });
      onSuccess();
      onOpenChange(false);
      reset();
      toast.success(
        tipoApoyo?.id
          ? "Apoyo actualizado exitosamente!"
          : "Apoyo guardado exitosamente!",
      );
    },
    onError: (error: any) => {
      setErrorServer(
        "Error al guardar el Apoyo: " + error?.response?.data?.error,
      );
      console.error("Error al guardar el Apoyo:", error);
    },
  });

  const onSubmit = async (data: ApoyoFormData) => {
    setErrorServer(null);
    mutation.mutate(data);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="!max-w-2xl flex flex-col max-h-[80vh] overflow-hidden">
        <DialogHeader className="pb-0">
          <DialogTitle className="flex items-center gap-2 text-xl">
            <UserIcon className="h-5 w-5 text-primary" />
            {tipoApoyo ? "Editar Apoyo" : "Nuevo Apoyo"}
          </DialogTitle>
        </DialogHeader>

        <div className="flex-1 overflow-y-auto min-h-0">
          <form onSubmit={handleSubmit(onSubmit)}>
            {errorServer && (
              <div className="bg-destructive/10 border border-destructive/20 rounded-lg p-3">
                <p className="text-sm text-destructive font-medium">
                  {errorServer}
                </p>
              </div>
            )}

            <div className="px-1 mt-2 mb-4">
              <div className="grid gap-3">
                <div className="space-y-2">
                  <Label htmlFor="Nombre" className="text-base font-semibold">
                    Nombre del Apoyo *
                  </Label>
                  <Input
                    id="Nombre"
                    type="text"
                    {...register("nombre")}
                    className="text-base h-10"
                  />
                  {errors.nombre && (
                    <p className="text-sm text-red-500 font-medium">
                      {errors.nombre.message}
                    </p>
                  )}
                </div>
              </div>
            </div>
          </form>
        </div>
        <DialogFooter className="flex-shrink-0 flex-row items-center justify-end border-t pt-3  bg-background">
          <DialogClose asChild>
            <Button
              type="button"
              variant="outline"
              onClick={() => onOpenChange(false)}
              disabled={mutation.isPending}
              className="min-w-[100px] h-11"
            >
              Cancelar
            </Button>
          </DialogClose>
          <Button
            type="button"
            onClick={handleSubmit(onSubmit)}
            disabled={mutation.isPending}
            className="min-w-[120px] h-11"
          >
            {mutation.isPending ? (
              <>
                <Loader className="h-4 w-4 mr-2 animate-spin" />
                Guardando...
              </>
            ) : tipoApoyo ? (
              <>
                <RefreshCcw className="h-4 w-4 mr-2 " />
                Actualizar Apoyo
              </>
            ) : (
              <>
                <Save className="h-4 w-4 mr-2" />
                Guardar Apoyo
              </>
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
