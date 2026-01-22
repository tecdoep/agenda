import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import {
  Sidebar,
  SidebarContent,
  SidebarFooter,
  SidebarGroup,
  SidebarGroupContent,
  SidebarGroupLabel,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarTrigger,
  useSidebar,
} from "@/components/ui/sidebar";
import AuthContext from "@/context/AuthContext";
import { logout } from "@/context/Jwt";
import {
  Calendar,
  LayoutDashboard,
  LogOut,
  Menu,
  Search,
  User,
  Users,
} from "lucide-react";
import { useContext, useState } from "react";
import { NavLink, useNavigate } from "react-router-dom";
import { toast } from "sonner";
import { ConfirmDialog } from "./ui/confirm-dialog";

const baseNavItems = [
  { title: "Dashboard", url: "/dashboard", icon: LayoutDashboard },
  { title: "Calendario", url: "/calendar", icon: Calendar },
  { title: "Buscar", url: "/search", icon: Search },
  { title: "Mi Pérfil", url: "/profile", icon: User },
];

const adminNavItems = [{ title: "Usuarios", url: "/users", icon: Users }];

export function AppSidebar() {
  const { state, isMobile } = useSidebar();
  const navigate = useNavigate();
  const collapsed = state === "collapsed";
  const path = window.location.pathname;
  const { claims, update } = useContext(AuthContext);
  const user = claims?.find((c) => c.key === "user");
  const [isExitOpen, setIsExitOpen] = useState(false);
  const currentPath = "/" + path.split("/").pop();

  const handleLogout = async () => {
    logout();
    update([]);
    navigate("/agenda/auth");
    toast.success("Sesión cerrada exitosamente");
  };

  const handleExit = () => {
    setIsExitOpen(true);
  };

  const getNavCls = ({ isActive }: { isActive: boolean }) => {
    return isActive
      ? " text-primary font-semibold border-l-4 border-primary hover:bg-pink-600"
      : "hover:bg-muted text-muted-foreground hover:text-foreground";
  };

  const getInitials = () => {
    return user?.value.substring(0, 2).toUpperCase();
  };

  const rolClaim = claims?.find((claim) => claim.key === "rol");
  const userRole = rolClaim?.value.toLowerCase();

  const navItems =
    userRole === "admin" ? [...baseNavItems, ...adminNavItems] : baseNavItems;

  return (
    <Sidebar collapsible="icon">
      <div className="p-4 border-b border-border/50 flex items-center justify-between transition-all duration-300">
        {(!collapsed || isMobile) && (
          <h1
            className={`${
              isMobile ? "text-xl" : "text-3xl"
            } font-bold bg-gradient-to-r from-primary to-accent bg-clip-text text-transparent py-2 animate-in fade-in-50 slide-in-from-left-5 duration-300`}
          >
            Mi Agenda
          </h1>
        )}
        {!isMobile && (
          <SidebarTrigger>
            <Menu className="h-12 w-12 transition-transform duration-200 hover:rotate-90 hover:scale-110" />
          </SidebarTrigger>
        )}
      </div>

      <SidebarContent>
        <SidebarGroup>
          <SidebarGroupLabel className={collapsed ? "sr-only" : ""}>
            Navegación
          </SidebarGroupLabel>
          <SidebarGroupContent>
            <SidebarMenu>
              {navItems.map((item) => (
                <SidebarMenuItem
                  key={item.title}
                  className={
                    !collapsed
                      ? "px-3 py-2 hover:bg-muted hover:text-foreground transition-all duration-200 hover:scale-105 hover:shadow-md"
                      : "py-3 hover:bg-muted hover:text-foreground transition-all duration-200 hover:scale-105 hover:shadow-md"
                  }
                >
                  <SidebarMenuButton
                    asChild
                    tooltip={item.title}
                    className="text-1xl font-semibold flex items-center gap-3 w-full transition-all duration-200"
                  >
                    <NavLink
                      to={item.url}
                      className={`${
                        currentPath === item.url
                          ? getNavCls({ isActive: true })
                          : "hover:bg-muted text-muted-foreground hover:text-foreground"
                      } transition-all duration-200 hover:translate-x-1`}
                    >
                      <item.icon className="h-10 w-10 transition-all duration-200" />
                      {!collapsed && (
                        <span className="animate-in fade-in-50 slide-in-from-left-2 duration-200">
                          {item.title}
                        </span>
                      )}
                    </NavLink>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              ))}
            </SidebarMenu>
          </SidebarGroupContent>
        </SidebarGroup>
      </SidebarContent>
      <SidebarFooter>
        <SidebarMenuButton
          onClick={handleExit}
          tooltip="Cerrar sesión"
          className="flex flex-col items-center gap-0 w-full justify-between hover:bg-muted/50 border-t border-border/50 h-30 transition-all duration-200 hover:scale-105 hover:shadow-lg"
        >
          <div className="w-full">
            {claims && (
              <div className="flex items-center gap-3">
                <Avatar className="h-10 w-10">
                  <AvatarFallback className="bg-primary/10 text-primary">
                    {getInitials()}
                  </AvatarFallback>
                </Avatar>
                {!collapsed && (
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-medium truncate">
                      {user?.value}
                    </p>
                    <p className="flex">Cerrar Sesión</p>
                  </div>
                )}
                <Avatar className="h-7 w-7">
                  <AvatarFallback className="text-black">
                    <LogOut className="h-5 w-5" />
                  </AvatarFallback>
                </Avatar>
              </div>
            )}
          </div>
        </SidebarMenuButton>
        <ConfirmDialog
          open={isExitOpen}
          onOpenChange={setIsExitOpen}
          title="¿Deseas salir del sistema?"
          confirmText="Salir"
          cancelText="Cancelar"
          variant="default"
          onConfirm={handleLogout}
        />
      </SidebarFooter>
    </Sidebar>
  );
}
