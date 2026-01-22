import { agendaApi } from "@/api/agenda.api";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import { Button } from "@/components/ui/button";
import {
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
} from "@/components/ui/input-group";
import { UserDialog } from "@/components/UserDialog";
import { useQuery } from "@tanstack/react-query";
import { Building, Edit, Plus, Search, Shield, Trash2 } from "lucide-react";
import { useEffect, useState } from "react";
import { toast } from "sonner";

interface Funcionario {
  idFuncionario: number;
  nombreFuncionario: string;
  cargo: string;
  telFuncionario: string;
}
export interface User {
  id: number;
  nombreUsuario: string;
  login: string;
  password?: string;
  confirmPassword?: string;
  fechaAlta?: Date;
  funcionarios: Funcionario[];
  email: string;
  activo: boolean;
  rol: string;
}
export default function Users() {
  const {
    data: users,
    isLoading,
    refetch,
  } = useQuery<User[]>({
    queryKey: ["usuarios"],
    queryFn: async () => {
      const response = await agendaApi.get("/User");
      return response.data;
    },
  });
  const [filteredUsers, setFilteredUsers] = useState<User[]>([]);
  const [searchText, setSearchText] = useState("");
  const [selectedUser, setSelectedUser] = useState<User>();
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [userToDelete, setUserToDelete] = useState<number | null>(null);

  useEffect(() => {
    let filtered = [...(users || [])];

    if (searchText.trim()) {
      const searchLower = searchText.toLowerCase();
      filtered = filtered.filter(
        (user) =>
          user.nombreUsuario?.toLowerCase().includes(searchLower) ||
          user.login.toLowerCase().includes(searchLower) ||
          user.rol?.toLowerCase().includes(searchLower) ||
          user.funcionarios?.some((funcionario) =>
            funcionario.nombreFuncionario.toLowerCase().includes(searchLower),
          ) ||
          (user.activo ? "Activo" : "Inactivo").includes(searchLower) ||
          user.email?.toLowerCase().includes(searchLower),
      );
    }
    setFilteredUsers(filtered);
  }, [searchText, users]);

  const handleNewUser = () => {
    setSelectedUser(undefined);
    setIsDialogOpen(true);
  };

  const handleEditUser = (id: number) => {
    const user = users?.find((e) => e.id === id);
    if (!user) return;
    setSelectedUser(user);
    setIsDialogOpen(true);
  };

  const confirmDelete = (id: number) => {
    setUserToDelete(id);
    setIsDeleteDialogOpen(true);
  };
  const handleDeleteUser = async () => {
    if (!userToDelete) return;
    const response = await agendaApi.delete(`/User/${userToDelete}`);
    if (!response.data.success) {
      toast.error(
        "Ocurrio un error al eliminar el usuario: " + response.data.error,
      );
      return;
    }
    refetch();
    setIsDeleteDialogOpen(false);
    setUserToDelete(null);
  };

  return (
    <>
      <div className="h-full flex flex-col space-y-6 py-8 px-8">
        <header className="flex flex-col gap-4">
          <div className="flex flex-col sm:flex-row sm:justify-between sm:items-center gap-4">
            <div>
              <h2 className="text-2xl font-bold text-slate-800">
                Gestión de Usuarios
              </h2>
              <p className="text-slate-500">
                Administra los accesos y roles del sistema
              </p>
            </div>
            <Button
              className="bg-primary text-white px-4 py-3 rounded-lg text-sm font-medium shadow-sm shadow-indigo-200 flex items-center gap-2"
              onClick={handleNewUser}
            >
              <Plus size={16} /> Nuevo Usuario
            </Button>
          </div>
          <div className="relative">
            <InputGroup className="py-6 bg-white rounded-xl shadow-sm">
              <InputGroupInput
                placeholder="Buscar por nombre, email, departamento o rol..."
                value={searchText}
                onChange={(e) => setSearchText(e.target.value)}
              />
              <InputGroupAddon>
                <Search />
              </InputGroupAddon>
              <InputGroupAddon align="inline-end">
                {filteredUsers?.length} Usuarios
              </InputGroupAddon>
            </InputGroup>
          </div>
        </header>

        <div className="flex-1 overflow-y-auto">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 pb-6">
            {!isLoading &&
              filteredUsers?.map((user) => (
                <div
                  key={user.id}
                  className="bg-white rounded-xl shadow-sm border border-slate-200 p-6 flex flex-col relative group hover:shadow-md transition-all"
                >
                  <div className="absolute top-4 right-4 flex space-x-2">
                    <Button
                      className="p-2 bg-slate-50 text-emerald-600 hover:bg-indigo-50 rounded-lg transition-colors"
                      title="Editar"
                      onClick={() => handleEditUser(user.id)}
                    >
                      <Edit size={16} />
                    </Button>
                    <Button
                      className="p-2 bg-slate-50 text-red-500 hover:bg-red-50 rounded-lg transition-colors"
                      title="Eliminar"
                      onClick={() => confirmDelete(user.id)}
                    >
                      <Trash2 size={16} />
                    </Button>
                  </div>

                  <div className="flex items-center gap-4 mb-4">
                    <div className="w-16 h-16 rounded-full bg-gradient-to-br from-pink-500 to-purple-500 flex items-center justify-center text-white text-2xl font-bold shadow-lg shadow-pink-200">
                      {user.nombreUsuario.charAt(0).toUpperCase()}
                    </div>
                    <div>
                      <h3 className="text-lg font-bold text-slate-800">
                        {user.nombreUsuario}
                      </h3>
                      <p className="text-slate-500 text-sm">{user.email}</p>
                    </div>
                  </div>

                  <div className="grid grid-cols-2 gap-4 mt-2">
                    <div className="bg-slate-50 p-3 rounded-lg border border-slate-100">
                      <p className="text-xs text-slate-400 font-semibold uppercase mb-1">
                        Rol
                      </p>
                      <p className="text-sm text-slate-700 font-medium flex items-center gap-2">
                        <Shield size={14} className="text-indigo-400" />{" "}
                        {user.rol}
                      </p>
                    </div>
                    <div className="bg-slate-50 p-3 rounded-lg border border-slate-100">
                      <p className="text-xs text-slate-400 font-semibold uppercase mb-1">
                        Departamento
                      </p>
                      <p className="text-sm text-slate-700 font-medium flex items-center gap-2">
                        <Building size={14} className="text-indigo-400" />{" "}
                      </p>
                    </div>
                  </div>

                  <div className="mt-4 pt-4 border-t border-slate-100 flex justify-between items-center">
                    <span
                      className={`px-3 py-1 rounded-full text-xs font-semibold ${
                        user.activo
                          ? "bg-green-100 text-green-700"
                          : "bg-red-100 text-red-700"
                      }`}
                    >
                      {user.activo ? "Activo" : "Inactivo"}
                    </span>
                    <span className="text-xs text-slate-400">
                      ID: #{user.id.toString().padStart(4, "0")}
                    </span>
                  </div>
                </div>
              ))}
          </div>
        </div>
      </div>
      <UserDialog
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={refetch}
        user={selectedUser}
      />
      <AlertDialog
        open={isDeleteDialogOpen}
        onOpenChange={setIsDeleteDialogOpen}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>
              ¿Dar de baja al usuario, no eliminará el registro?
            </AlertDialogTitle>
            <AlertDialogDescription>
              El usuario no podrá acceder a la plataforma, pero es posible
              volver a activarlo
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancelar</AlertDialogCancel>
            <AlertDialogAction
              onClick={handleDeleteUser}
              className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            >
              Si, dar de baja
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </>
  );
}
