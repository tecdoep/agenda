import { agendaApi } from "@/api/agenda.api";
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
import AuthContext from "@/context/AuthContext";
import { getClaims, saveToken } from "@/context/Jwt";
import { Calendar, Eye, EyeOff, Lock, LogInIcon, User } from "lucide-react";
import { useContext, useState } from "react";
import { useNavigate } from "react-router-dom";
import { toast } from "sonner";

export default function Auth() {
  const navigate = useNavigate();
  const [usuario, setUsuario] = useState("");
  const [password, setPassword] = useState("");
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const { update } = useContext(AuthContext);

  const handleSignIn = async (e: React.FormEvent) => {
    console.log("baseurl:", import.meta.env.VITE_API_BASE_URL);
    e.preventDefault();
    setLoading(true);
    debugger;
    try {
      const loginReponse = await agendaApi.post("/User/login", {
        usuario,
        password,
      });

      saveToken(loginReponse.data);
      update(getClaims());
      setLoading(false);
      toast.success("Sesión iniciada exitosamente!");
      const rol = getClaims()?.find((claim) => claim.key === "rol");
      if (rol?.value.toLowerCase() === "seguimiento") {
        navigate("/seguimientos");
        return;
      }
      navigate("/dashboard");
    } catch (error) {
      toast.error("Error al iniciar sesión: credeciales no válidas");
      setLoading(false);
      return;
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center relative overflow-hidden p-4">
      <div
        className="absolute inset-0 bg-gradient-to-br from-primary/20 via-accent/10 to-primary/20 animate-pulse"
        style={{ animationDuration: "8s" }}
      />
      <div className="absolute inset-0 opacity-10">
        <svg width="100%" height="100%" xmlns="http://www.w3.org/2000/svg">
          <defs>
            <pattern
              id="grid"
              width="60"
              height="60"
              patternUnits="userSpaceOnUse"
            >
              <circle cx="30" cy="30" r="2" fill="hsl(var(--primary))" />
              <circle cx="0" cy="0" r="2" fill="hsl(var(--primary))" />
              <circle cx="60" cy="0" r="2" fill="hsl(var(--primary))" />
              <circle cx="0" cy="60" r="2" fill="hsl(var(--primary))" />
              <circle cx="60" cy="60" r="2" fill="hsl(var(--primary))" />
            </pattern>
          </defs>
          <rect width="100%" height="100%" fill="url(#grid)" />
        </svg>
      </div>

      {/* Floating decorative circles */}
      <div
        className="absolute top-20 left-10 w-72 h-72 bg-primary/20 rounded-full blur-3xl animate-pulse"
        style={{ animationDuration: "6s" }}
      />
      <div
        className="absolute bottom-20 right-10 w-96 h-96 bg-accent/20 rounded-full blur-3xl animate-pulse"
        style={{ animationDuration: "8s", animationDelay: "2s" }}
      />
      <Card className="w-full max-w-md shadow-2xl relative z-10 backdrop-blur-sm bg-card/95 border-2 border-primary/20">
        <CardHeader className="text-center space-y-3">
          <div className="flex justify-center mb-2">
            <div className="h-20 w-20 rounded-full bg-gradient-to-br from-primary to-accent flex items-center justify-center">
              <Calendar className="h-12 w-12  text-white" />
            </div>
          </div>
          <CardTitle className="text-4xl font-bold bg-gradient-to-r from-primary to-accent bg-clip-text text-transparent">
            Agenda <br /> DIF CHIAPAS
          </CardTitle>
          <CardDescription className="hidden md:block">
            Accede a tu cuenta para gestionar tus eventos y tareas.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSignIn} className="flex flex-col gap-4">
            <div className="space-y-2">
              <Label htmlFor="email-signin">Usuario</Label>
              <div className="relative group">
                <User
                  className="absolute left-3 top-3 text-emerald-500 group-focus-within:text-pink-600 transition-colors"
                  size={20}
                />
                <Input
                  id="usuario"
                  type="text"
                  placeholder="Mi usuario"
                  className="py-6 pl-10"
                  value={usuario}
                  onChange={(e) => setUsuario(e.target.value)}
                  required
                />
              </div>
            </div>
            <div className="space-y-2">
              <Label htmlFor="password-signin">Contraseña</Label>
              <div className="relative group">
                <Lock
                  className="absolute left-3 top-3 text-emerald-500 group-focus-within:text-pink-600 transition-colors"
                  size={20}
                />
                <Input
                  id="password-signin"
                  type={showPassword ? "text" : "password"}
                  placeholder="********"
                  className="py-6 pl-10"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                />

                {showPassword ? (
                  <Eye
                    className="absolute right-3 top-3 text-emerald-600 group-focus-within:text-pink-600 transition-colors"
                    size={25}
                    onClick={() => setShowPassword(!showPassword)}
                  />
                ) : (
                  <EyeOff
                    className="absolute right-3 top-3 text-pink-600 group-focus-within:text-pink-600 transition-colors"
                    size={25}
                    onClick={() => setShowPassword(!showPassword)}
                  />
                )}
              </div>
            </div>
            <Button
              type="submit"
              className="w-full font-semibold py-6 rounded-lg shadow-lg shadow-pink-600/40 transform transition hover:-translate-y-1 active:scale-95 duration-200 mt-4"
              disabled={loading}
            >
              <LogInIcon />
              {loading ? "Cargando..." : "Iniciar Sesión"}
            </Button>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
