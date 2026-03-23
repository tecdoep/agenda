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
import type { TipoPersona } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Loader, RefreshCcw, Save, UserIcon } from "lucide-react";
import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";

interface PersonaDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  tipoPersona: TipoPersona | undefined;
  onSuccess: () => void;
}

const personaSchema = z.object({
  nombre: z.string().min(1, "El nombre del apoyo es requerido"),
});

type PersonaFormData = z.infer<typeof personaSchema>;
export function PersonaDialog({
  open,
  onOpenChange,
  tipoPersona,
  onSuccess,
}: PersonaDialogProps) {
  const queryClient = useQueryClient();
  const [errorServer, setErrorServer] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<PersonaFormData>({
    resolver: zodResolver(personaSchema),
    mode: "onChange",
    defaultValues: {
      nombre: "",
    },
  });

  const mutation = useMutation({
    mutationFn: async (data: PersonaFormData) => {
      if (tipoPersona?.id) {
        return agendaApi.put(`/TipoPersona/${tipoPersona.id}`, data);
      }
      return agendaApi.post("/TipoPersona", data);
    },
    onSuccess: (resp) => {
      if (!resp.data.success) {
        toast.error("Ocurrió un error al guardar la Persona");
        setErrorServer("Error al guardar la Persona");
        return;
      }
      queryClient.invalidateQueries({ queryKey: ["catalogo-tipo-persona"] });
      onSuccess();
      onOpenChange(false);
      reset();
      toast.success(
        tipoPersona?.id
          ? "Persona actualizada exitosamente!"
          : "Persona guardada exitosamente!",
      );
    },
    onError: (error: any) => {
      setErrorServer(
        "Error al guardar la Persona: " + error?.response?.data?.error,
      );
      console.error("Error al guardar la Persona:", error);
    },
  });

  useEffect(() => {
    if (open) {
      const formValues = {
        nombre: tipoPersona?.nombre || "",
      };
      reset(formValues);
      setErrorServer(null);
    }
  }, [tipoPersona, open, reset]);

  const onSubmit = async (data: PersonaFormData) => {
    setErrorServer(null);
    mutation.mutate(data);
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="!max-w-1xl flex flex-col max-h-[80vh] overflow-hidden">
        <DialogHeader className="pb-0">
          <DialogTitle className="flex items-center gap-2 text-xl">
            <UserIcon className="h-5 w-5 text-primary" />
            {tipoPersona ? "Editar Persona" : "Nueva Persona"}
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
                    Nombre de la Persona *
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
            ) : tipoPersona ? (
              <>
                <RefreshCcw className="h-4 w-4 mr-2 " />
                Actualizar Persona
              </>
            ) : (
              <>
                <Save className="h-4 w-4 mr-2" />
                Guardar Persona
              </>
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
