import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { CustomAlertDialog } from "@/components/ui/CustomAlertDialog";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
} from "@/components/ui/input-group";
import { PersonaDialog } from "@/features/catalogos/personas/components/PersonaDialog";
import PersonasTable from "@/features/catalogos/personas/components/PersonasTable";
import { useSeguimientoCatalogos } from "@/features/seguimientos/hooks/useSeguimientoCatalogos";
import type { TipoPersona } from "@/types/EventoModel";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Plus, Search } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

export default function PersonasPage() {
  const queryClient = useQueryClient();
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [searchText, setSearchText] = useState("");
  const [selectedPersona, setSelectedPersona] = useState<TipoPersona>();

  const { tiposPersona, isLoadingPersona } = useSeguimientoCatalogos();
  const onEdit = (tipoPersona: TipoPersona) => {
    setSelectedPersona(tipoPersona);
    setIsDialogOpen(true);
  };
  const onDelete = (tipoPersona: TipoPersona) => {
    setSelectedPersona(tipoPersona);
    setIsDeleteDialogOpen(true);
  };
  const nuevaPersona = () => {
    setSelectedPersona(undefined);
    setIsDialogOpen(true);
  };
  const deleteMutation = useMutation({
    mutationFn: async () =>
      await agendaApi.delete(`/TipoPersona/${selectedPersona?.id}`),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["catalogo-tipo-persona"] });
      toast.success("Tipo de Persona eliminada exitosamente");
    },
    onError: () => {
      toast.error("Ocurrio un error al eliminar la Persona");
    },
  });
  const handleDeletePersona = () => {
    deleteMutation.mutateAsync();
    setIsDeleteDialogOpen(false);
  };

  return (
    <div className="h-full flex flex-col space-y-6 py-8 px-8">
      <header className="flex flex-col gap-4">
        <div className="flex flex-col sm:flex-row sm:justify-between sm:items-center gap-4">
          <div>
            <h2 className="text-2xl font-bold text-slate-800">
              Gestión de Personas
            </h2>
            <p className="text-slate-500">Administra las Personas</p>
          </div>
          <Button
            className="bg-primary text-white px-4 py-3 rounded-lg text-sm font-medium shadow-sm shadow-indigo-200 flex items-center gap-2"
            onClick={nuevaPersona}
          >
            <Plus size={16} /> Nueva Persona
          </Button>
        </div>
        <div className="relative">
          <InputGroup className="py-6 bg-white rounded-xl shadow-sm">
            <InputGroupInput
              placeholder="Buscar Por id, nombre"
              value={searchText}
              onChange={(e) => setSearchText(e.target.value)}
            />
            <InputGroupAddon>
              <Search />
            </InputGroupAddon>
            <InputGroupAddon align="inline-end">
              {tiposPersona.length} Personas
            </InputGroupAddon>
          </InputGroup>
        </div>
      </header>
      <Card>
        <CardContent>
          <PersonasTable
            data={tiposPersona.filter((p) =>
              p.nombre.toLowerCase().includes(searchText.toLowerCase()),
            )}
            isLoading={isLoadingPersona}
            onEdit={onEdit}
            onDelete={onDelete}
          />
        </CardContent>
      </Card>
      <PersonaDialog
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={() => setIsDialogOpen(false)}
        tipoPersona={selectedPersona}
      />
      <CustomAlertDialog
        open={isDeleteDialogOpen}
        onOpenChange={setIsDeleteDialogOpen}
        msj={`¿Desea eliminar la Persona: ${selectedPersona?.nombre}?`}
        description="Esta acción no se puede deshacer"
        textSuccess="Si, Eliminar"
        onSuccess={handleDeletePersona}
      />
    </div>
  );
}
