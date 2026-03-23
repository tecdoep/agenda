import { agendaApi } from "@/api/agenda.api";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { CustomAlertDialog } from "@/components/ui/CustomAlertDialog";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
} from "@/components/ui/input-group";
import { ApoyoDialog } from "@/features/catalogos/apoyos/components/ApoyoDialog";
import ApoyosTable from "@/features/catalogos/apoyos/components/apoyosTable";
import { useSeguimientoCatalogos } from "@/features/seguimientos/hooks/useSeguimientoCatalogos";
import type { TipoApoyo } from "@/types/EventoModel";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Plus, Search } from "lucide-react";
import { useState } from "react";
import { toast } from "sonner";

export default function ApoyosPage() {
  const queryClient = useQueryClient();
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [searchText, setSearchText] = useState("");
  const [selectedApoyo, setSelectedApoyo] = useState<TipoApoyo>();

  const { tiposApoyo, isLoadingApoyo } = useSeguimientoCatalogos();
  const onEdit = (tipoApoyo: TipoApoyo) => {
    setSelectedApoyo(tipoApoyo);
    setIsDialogOpen(true);
  };
  const onDelete = (tipoApoyo: TipoApoyo) => {
    setSelectedApoyo(tipoApoyo);
    setIsDeleteDialogOpen(true);
  };
  const nuevoApoyo = () => {
    setSelectedApoyo(undefined);
    setIsDialogOpen(true);
  };

  const deleteMutation = useMutation({
    mutationFn: async () =>
      await agendaApi.delete(`/TipoApoyo/${selectedApoyo?.id}`),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["catalogo-tipo-apoyo"] });
      toast.success("Apoyo eliminado exitosamente");
    },
    onError: () => {
      toast.error("Ocurrio un error al eliminar el Apoyo");
    },
  });
  const handleDeleteApoyo = () => {
    deleteMutation.mutateAsync();
    setIsDeleteDialogOpen(false);
  };

  return (
    <div className="h-full flex flex-col space-y-6 py-8 px-8">
      <header className="flex flex-col gap-4">
        <div className="flex flex-col sm:flex-row sm:justify-between sm:items-center gap-4">
          <div>
            <h2 className="text-2xl font-bold text-slate-800">
              Gestión de Apoyos
            </h2>
            <p className="text-slate-500">Administra los apoyos</p>
          </div>
          <Button
            className="bg-primary text-white px-4 py-3 rounded-lg text-sm font-medium shadow-sm shadow-indigo-200 flex items-center gap-2"
            onClick={nuevoApoyo}
          >
            <Plus size={16} /> Nuevo Apoyo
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
              {tiposApoyo.length} Apoyos
            </InputGroupAddon>
          </InputGroup>
        </div>
      </header>
      <Card>
        <CardContent>
          <ApoyosTable
            data={tiposApoyo.filter((t) =>
              t.nombre.toLowerCase().includes(searchText.toLowerCase()),
            )}
            isLoading={isLoadingApoyo}
            onEdit={onEdit}
            onDelete={onDelete}
          />
        </CardContent>
      </Card>
      <ApoyoDialog
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={() => setIsDialogOpen(false)}
        tipoApoyo={selectedApoyo}
      />
      <CustomAlertDialog
        open={isDeleteDialogOpen}
        onOpenChange={setIsDeleteDialogOpen}
        msj={`¿Desea eliminar el Apoyo: ${selectedApoyo?.nombre}?`}
        description="Esta acción no se puede deshacer"
        textSuccess="Si, Eliminar"
        onSuccess={handleDeleteApoyo}
      />
    </div>
  );
}
