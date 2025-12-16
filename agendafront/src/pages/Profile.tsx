import { agendaApi } from "@/api/agenda.api";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { zodResolver } from "@hookform/resolvers/zod";
import { useQuery } from "@tanstack/react-query";
import { Save } from "lucide-react";
import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import { z } from "zod";
interface User {
  id: number;
  nombreUsuario: string;
  login: string;
  fechaAlta: Date;
  funcionariosNombres: string[];
  email: string;
}

const userSchema = z
  .object({
    NombreUsuario: z.string().min(1, "El nombre del usuario es requerido"),
    email: z.email("El correo es requerido").min(1, "El correo es requerido"),
    funcionarios: z.array(z.string()),
    password: z.string().optional(),
    confirmPassword: z.string().optional(),
  })
  .refine(
    (data) => {
      if (data.password && data.password.trim() !== "") {
        return data.password.length >= 6;
      }
      return true;
    },
    {
      message: "La contraseña debe tener al menos 6 caracteres",
      path: ["password"],
    }
  )
  .refine(
    (data) => {
      if (data.password && data.password.trim() !== "") {
        return data.password === data.confirmPassword;
      }
      return true;
    },
    {
      message: "Las contraseñas no coinciden",
      path: ["confirmPassword"],
    }
  );

type UserFormData = z.infer<typeof userSchema>;
export default function Profile() {
  const [showPasswordFields, setShowPasswordFields] = useState(false);
  const {
    data: usuario,
    refetch,
    isLoading,
  } = useQuery<User>({
    queryKey: ["perfil"],
    queryFn: async () => {
      const response = await agendaApi.get("/User/logged");
      return response.data;
    },
  });

  const {
    register,
    handleSubmit,
    formState: { errors },
    reset,
  } = useForm<UserFormData>({
    resolver: zodResolver(userSchema),
    defaultValues: {
      NombreUsuario: "",
      email: "",
      funcionarios: [],
      password: "",
      confirmPassword: "",
    },
  });

  useEffect(() => {
    if (usuario && !isLoading) {
      const formValues = {
        NombreUsuario: usuario.nombreUsuario || "",
        email: usuario.email || "",
        funcionarios: usuario.funcionariosNombres || [],
      };
      reset(formValues);
    }
  }, [usuario, isLoading, reset]);
  const getInitials = (name: string) => {
    const names = name.split(" ");
    if (names.length > 1) {
      return names[0][0] + names[1][0];
    }
    return names[0][0];
  };

  const onSubmit = async (data: UserFormData) => {
    try {
      const payload: {
        NombreUsuario: string;
        email: string;
        funcionarios: string[];
        Password?: string;
      } = {
        NombreUsuario: data.NombreUsuario,
        email: data.email,
        funcionarios: data.funcionarios,
      };

      if (data.password && data.password.trim() !== "") {
        payload.Password = data.password;
      }

      await agendaApi.put("/User/profile", payload);
      toast.success("Perfil actualizado correctamente");
      refetch();
      if (showPasswordFields) {
        setShowPasswordFields(false);
      }
    } catch {
      toast.error("Error al actualizar el perfil");
    }
  };
  return (
    <div className=" mx-auto py-8 px-8">
      <h1 className="text-3xl font-bold mb-8 hidden md:block">Mi Perfil</h1>

      <Card className="pt-0 shadow-lg border-0 overflow-hidden">
        <CardHeader className="p-0 relative">
          <div className="bg-gradient-to-br from-slate-50 via-blue-50 to-indigo-100 dark:from-slate-800 dark:via-slate-700 dark:to-slate-800 p-8 relative overflow-hidden">
            {/* Decorative elements */}
            <div className="absolute inset-0 bg-gradient-to-br from-blue-500/5 to-purple-500/10"></div>
            <div className="absolute top-0 right-0 w-32 h-32 bg-gradient-to-bl from-blue-200/20 to-transparent rounded-full blur-xl"></div>
            <div className="absolute bottom-0 left-0 w-24 h-24 bg-gradient-to-tr from-purple-200/20 to-transparent rounded-full blur-xl"></div>

            <div className="flex md:flex-row flex-col items-center gap-6 relative z-10">
              <Avatar className="md:h-32 md:w-32 h-24 w-24 shadow-xl border-4 border-white/50 backdrop-blur-sm ring-2 ring-blue-100/50">
                <AvatarImage src={""} alt={``} />
                <AvatarFallback className="md:text-4xl text-3xl font-bold bg-gradient-to-br from-pink-500 to-purple-600 text-white">
                  {getInitials(usuario?.nombreUsuario || "SN")}
                </AvatarFallback>
              </Avatar>
              <div className="flex-1 flex flex-col items-center justify-center md:items-start md:justify-start">
                <CardTitle className="text-slate-800 dark:text-white font-bold md:text-3xl text-xl mb-2 tracking-tight">
                  Información Personal
                </CardTitle>
                <CardDescription className="text-slate-600 dark:text-slate-300 font-medium md:text-lg text-base opacity-90">
                  Actualiza tu información de perfil
                </CardDescription>
                {usuario?.nombreUsuario && (
                  <div className="mt-3 inline-flex items-center px-3 py-1 rounded-full bg-white/60 dark:bg-slate-700/60 backdrop-blur-sm border border-white/20">
                    <span className="text-sm font-semibold text-slate-700 dark:text-slate-200">
                      {usuario.nombreUsuario}
                    </span>
                  </div>
                )}
              </div>
            </div>
          </div>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
            <div className="space-y-2">
              <Label htmlFor="email">Correo Electrónico</Label>
              <Input
                id="email"
                type="email"
                placeholder="micorreo@example.com"
                {...register("email")}
              />
              {errors.email && (
                <p className="text-red-500 text-sm">{errors.email.message}</p>
              )}
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="nombre">Nombre</Label>
                <Input
                  id="nombre"
                  type="text"
                  placeholder="Tu nombre"
                  {...register("NombreUsuario")}
                />
                {errors.NombreUsuario && (
                  <p className="text-red-500 text-sm">
                    {errors.NombreUsuario.message}
                  </p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor="username">Usuario</Label>
                <Input
                  id="username"
                  type="text"
                  disabled
                  value={usuario?.login}
                  placeholder="Nombre de usuario"
                  className="bg-muted"
                />
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="fecha_alta">Fecha de Alta</Label>
              <Input
                id="fecha_alta"
                type="date"
                placeholder="Tu fecha"
                value={
                  usuario?.fechaAlta
                    ? new Date(usuario.fechaAlta).toISOString().split("T")[0]
                    : ""
                }
                disabled
                className="bg-muted"
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="funcionarios">Ver los eventos de</Label>
              <div className="space-y-2">
                {usuario?.funcionariosNombres?.map((fun, index) => (
                  <div
                    key={`funcionario-${index}`}
                    className="flex items-center gap-2 p-2 border rounded-md bg-muted"
                  >
                    <Avatar className="h-8 w-8">
                      <AvatarImage src={""} alt={fun} />
                      <AvatarFallback className="text-xs font-semibold bg-primary text-white">
                        {getInitials(fun)}
                      </AvatarFallback>
                    </Avatar>
                    <p className="text-sm font-semibold">{fun}</p>
                  </div>
                ))}
              </div>
            </div>
            <div className="space-y-4">
              <button
                type="button"
                onClick={() => setShowPasswordFields(!showPasswordFields)}
                className="text-sm text-primary hover:underline cursor-pointer"
              >
                ¿Cambiar contraseña?
              </button>

              {showPasswordFields && (
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div className="space-y-2">
                    <Label htmlFor="nombre">Nueva Contraseña</Label>
                    <Input
                      id="password"
                      type="password"
                      placeholder="Tu nueva contraseña"
                      {...register("password")}
                    />
                    {errors.password && (
                      <p className="text-red-500 text-sm">
                        {errors.password.message}
                      </p>
                    )}
                  </div>
                  <div className="space-y-2">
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
            <div className="flex gap-3">
              <Button type="submit">
                <Save className="mr-2 h-4 w-4" />
                Guardar Cambios
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
