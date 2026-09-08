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
import { useLocationData } from "@/hooks/useLocationData";
import type { User } from "@/pages/Users";
import type { Rol } from "@/types/EventoModel";
import { zodResolver } from "@hookform/resolvers/zod";
import { Loader, RefreshCcw, Save, UserIcon } from "lucide-react";
import { useEffect, useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";
import { MultiSelectCombobox } from "./ui/multi-select-combobox";

interface UserDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  user: User | undefined;
  roles: Rol[] | undefined;
  onSuccess: () => void;
}

const createUserSchema = (isNewUser: boolean) => {
  const baseSchema = z.object({
    NombreUsuario: z.string().min(1, "El nombre del usuario es requerido"),
    Login: z.string().min(1, "El username es requerido"),
    email: z.email("El correo es requerido").min(1, "El correo es requerido"),
    funcionariosIds: z.array(z.string()),
    rol: z.string().min(1, "El rol es requerido"),
    activo: z.boolean(),
  });

  if (isNewUser) {
    return baseSchema
      .extend({
        Contraseña: z
          .string()
          .min(6, "La contraseña debe tener al menos 6 caracteres"),
        confirmPassword: z.string().min(1, "Confirma tu contraseña"),
      })
      .refine((data) => data.Contraseña === data.confirmPassword, {
        message: "Las contraseñas no coinciden",
        path: ["confirmPassword"],
      });
  } else {
    return baseSchema
      .extend({
        Contraseña: z.string().optional(),
        confirmPassword: z.string().optional(),
      })
      .refine(
        (data) => {
          if (data.Contraseña && data.Contraseña.length > 0) {
            return data.Contraseña.length >= 6;
          }
          return true;
        },
        {
          message: "La contraseña debe tener al menos 6 caracteres",
          path: ["Contraseña"],
        },
      )
      .refine(
        (data) => {
          if (data.Contraseña && data.Contraseña.length > 0) {
            return data.Contraseña === data.confirmPassword;
          }
          return true;
        },
        {
          message: "Las contraseñas no coinciden",
          path: ["confirmPassword"],
        },
      );
  }
};

export function UserDialog({
  open,
  onOpenChange,
  user,
  roles,
  onSuccess,
}: UserDialogProps) {
  const [showPasswordFields, setShowPasswordFields] = useState(false);
  const [loading, setLoading] = useState(false);
  const [errorServer, setErrorServer] = useState<string | null>(null);

  const { funcionarios: funcionariosCat } = useLocationData();

  const userSchema = createUserSchema(!user);
  type UserFormData = z.infer<typeof userSchema>;

  const {
    register,
    handleSubmit,
    control,
    formState: { errors },
    reset,
  } = useForm<UserFormData>({
    resolver: zodResolver(userSchema),
    mode: "onChange",
    defaultValues: {
      NombreUsuario: "",
      Login: "",
      email: "",
      Contraseña: "",
      confirmPassword: "",
      funcionariosIds: [],
      rol: "",
      activo: true,
    },
  });

  useEffect(() => {
    if (open) {
      const formValues = {
        NombreUsuario: user?.nombreUsuario || "",
        Login: user?.login || "",
        email: user?.email || "",
        Contraseña: user?.password || "",
        confirmPassword: user?.confirmPassword || "",
        funcionariosIds:
          user?.funcionarios?.map((f) => f.idFuncionario.toString()) || [],
        rol: user?.rol || "",
        activo: user?.activo || false,
      };
      reset(formValues);
      setErrorServer(null);
    }
  }, [user, open, reset]);

  const onSubmit = async (data: UserFormData) => {
    setLoading(true);
    setErrorServer(null);

    try {
      let resp;
      if (user?.id) {
        if (data.Contraseña === "") delete data.Contraseña;
        resp = await agendaApi.put(`/User/${user.id}`, {
          ...data,
          rolesIds: [data.rol],
        });
      } else {
        resp = await agendaApi.post("/User/register", {
          ...data,
          rolesIds: [data.rol],
        });
      }
      if (!resp.data.success) {
        toast.error("Ocurrio un error al guardar el usuario");
        setErrorServer("Error al guardar el Usuario");
        return;
      }
      onSuccess();
      onOpenChange(false);
      reset();
      toast.success(
        user?.id
          ? "Usuario actualizado exitosamente!"
          : "Usuario guardado exitosamente!",
      );
    } catch (error: any) {
      setErrorServer(
        "Error al guardar el Usuario: " + error?.response?.data?.error,
      );
      console.error("Error al guardar el Usuario:", error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="!max-w-4xl flex flex-col max-h-[90vh] overflow-hidden">
        <DialogHeader className="pb-0">
          <DialogTitle className="flex items-center gap-2 text-xl">
            <UserIcon className="h-5 w-5 text-primary" />
            {user ? "Editar Usuario" : "Nuevo Usuario"}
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

            <div className="px-1 mt-2">
              <div className="grid gap-3">
                <div className="space-y-2">
                  <Label
                    htmlFor="NombreUsuario"
                    className="text-base font-semibold"
                  >
                    Nombre Completo *
                  </Label>
                  <Input
                    id="NombreUsuario"
                    type="text"
                    {...register("NombreUsuario")}
                    className="text-base h-10"
                  />
                  {errors.NombreUsuario && (
                    <p className="text-sm text-red-500 font-medium">
                      {errors.NombreUsuario.message}
                    </p>
                  )}
                </div>
                <div className="grid gap-4 md:grid-cols-2">
                  <div className="">
                    <Label htmlFor="email" className="text-base font-semibold">
                      Email *
                    </Label>
                    <Input
                      id="email"
                      type="email"
                      {...register("email")}
                      className="text-base h-10"
                    />
                    {errors.email && (
                      <p className="text-sm text-red-500 font-semibold">
                        {errors.email.message}
                      </p>
                    )}
                  </div>
                  <div>
                    <Label htmlFor="fin" className="text-base font-semibold">
                      Clave de Usuario (Login) *
                    </Label>
                    <Input
                      id="login"
                      type="text"
                      {...register("Login")}
                      className="text-base h-10"
                    />
                    {errors.Login && (
                      <p className="text-sm text-red-500 font-semibold">
                        {errors.Login.message}
                      </p>
                    )}
                  </div>
                </div>
                <div className="grid gap-4 md:grid-cols-2 ">
                  <div className="space-y-4">
                    <Label htmlFor="activo">Estado del Usuario</Label>
                    <Controller
                      name="activo"
                      control={control}
                      render={({ field }) => (
                        <div className=" flex flex-row gap-4  pb-3 ">
                          {["Activo", "Inactivo"].map((status) => (
                            <button
                              key={status}
                              type="button"
                              onClick={() =>
                                field.onChange(
                                  status === "Activo" ? true : false,
                                )
                              }
                              className={` p-2 rounded-sm text-white transition-transform hover:scale-110 ${
                                field.value ===
                                (status === "Activo" ? true : false)
                                  ? "border-foreground scale-110 bg-accent"
                                  : "border-transparent  bg-muted-foreground/50"
                              }`}
                            >
                              {status}
                            </button>
                          ))}
                        </div>
                      )}
                    />
                  </div>
                  <div className="space-y-4">
                    <Label htmlFor="rol">Rol del Usuario</Label>
                    <Controller
                      name="rol"
                      control={control}
                      render={({ field }) => (
                        <div className=" flex flex-row gap-4  pb-3 ">
                          {roles?.map((rol) => (
                            <button
                              key={rol.id}
                              type="button"
                              onClick={() => field.onChange(rol.id.toString())}
                              className={` p-2 rounded-sm text-white transition-transform hover:scale-110 ${
                                field.value === rol.id.toString()
                                  ? "border-foreground scale-110 bg-accent"
                                  : "border-transparent  bg-muted-foreground/50"
                              }`}
                            >
                              {rol.nombre}
                            </button>
                          ))}
                        </div>
                      )}
                    />
                  </div>
                </div>
                <div className="space-y-4">
                  {user && (
                    <button
                      type="button"
                      onClick={() => setShowPasswordFields(!showPasswordFields)}
                      className="text-sm text-primary hover:underline cursor-pointer"
                    >
                      ¿Cambiar contraseña?
                    </button>
                  )}

                  {(!user || showPasswordFields) && (
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                      <div className="space-y-3">
                        <Label htmlFor="nombre">Nueva Contraseña</Label>
                        <Input
                          id="password"
                          type="password"
                          placeholder="Tu nueva contraseña"
                          {...register("Contraseña")}
                        />
                        {errors.Contraseña && (
                          <p className="text-red-500 text-sm">
                            {errors.Contraseña.message}
                          </p>
                        )}
                      </div>
                      <div className="space-y-3">
                        <Label htmlFor="nombre">Confirmar Contraseña</Label>
                        <Input
                          id="password_confirm"
                          type="password"
                          placeholder="Confirma tu nueva contraseña"
                          {...register("confirmPassword")}
                        />
                        {errors.confirmPassword && (
                          <p className="text-red-500 text-sm">
                            {errors.confirmPassword.message}
                          </p>
                        )}
                      </div>
                    </div>
                  )}
                </div>
                <div className="space-y-3">
                  <Label
                    htmlFor="funcionarios_ids"
                    className="text-base font-medium"
                  >
                    Funcionarios de la agenda *
                  </Label>
                  <Controller
                    name="funcionariosIds"
                    control={control}
                    render={({ field }) => (
                      <MultiSelectCombobox
                        className="h-10"
                        options={funcionariosCat.map((f) => ({
                          value: f.idFuncionario.toString(),
                          label: f.nombreFuncionario || "Vacante",
                        }))}
                        placeholder="Buscar y seleccionar funcionarios..."
                        searchPlaceholder="Escribir para buscar..."
                        showBadges={false}
                        maxLabels={4}
                        value={field.value}
                        onChange={field.onChange}
                      />
                    )}
                  />
                  {errors.funcionariosIds && (
                    <p className="text-red-500 text-sm font-medium">
                      {errors.funcionariosIds.message}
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
              disabled={loading}
              className="min-w-[100px] h-11"
            >
              Cancelar
            </Button>
          </DialogClose>
          <Button
            type="button"
            onClick={handleSubmit(onSubmit)}
            disabled={loading}
            className="min-w-[120px] h-11"
          >
            {loading ? (
              <>
                <Loader className="h-4 w-4 mr-2 animate-spin" />
                Guardando...
              </>
            ) : user ? (
              <>
                <RefreshCcw className="h-4 w-4 mr-2 " />
                Actualizar Usuario
              </>
            ) : (
              <>
                <Save className="h-4 w-4 mr-2" />
                Guardar Usuario
              </>
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
