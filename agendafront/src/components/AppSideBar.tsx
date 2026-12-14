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
  SidebarMenuSub,
  SidebarMenuSubButton,
  SidebarMenuSubItem,
  SidebarTrigger,
  useSidebar,
} from "@/components/ui/sidebar";
import AuthContext from "@/context/AuthContext";
import { logout } from "@/context/Jwt";
import {
  Calendar,
  ChevronDown,
  Handshake,
  LayoutDashboard,
  LogOut,
  Menu,
  Search,
  Sheet,
  TrendingUp,
  User,
  Users,
} from "lucide-react";
import { useContext, useState } from "react";
import { NavLink, useNavigate } from "react-router-dom";
import { toast } from "sonner";
import { ConfirmDialog } from "./ui/confirm-dialog";

interface NavChild {
  title: string;
  url: string;
  icon: React.ComponentType<{ className?: string }>;
}

interface NavItem {
  title: string;
  url: string;
  icon: React.ComponentType<{ className?: string }>;
  children?: NavChild[];
}

const baseNavItems: NavItem[] = [
  { title: "Dashboard", url: "/dashboard", icon: LayoutDashboard },
  { title: "Calendario", url: "/calendar", icon: Calendar },
  { title: "Buscar", url: "/search", icon: Search },
  { title: "Mi Pérfil", url: "/profile", icon: User },
  { title: "Seguimientos", url: "/seguimientos", icon: Handshake },
  {
    title: "Reportes",
    url: "",
    icon: TrendingUp,
    children: [
      { title: "Seguimiento", url: "/reportes/segumiento", icon: Sheet },
    ],
  },
];

const seguimientoNavItems: NavItem[] = [
  { title: "Mi Pérfil", url: "/profile", icon: User },
  { title: "Seguimientos", url: "/seguimientos", icon: Handshake },
];

const adminNavItems: NavItem[] = [
  { title: "Usuarios", url: "/users", icon: Users },
  {
    title: "Catalogos",
    url: "",
    icon: Menu,
    children: [
      { title: "Apoyos", url: "/catalogo/apoyos", icon: Handshake },
      { title: "Personas", url: "/catalogo/personas", icon: Users },
    ],
  },
];

export function AppSidebar() {
  const { state, isMobile } = useSidebar();
  const navigate = useNavigate();
  const collapsed = state === "collapsed";
  const path = window.location.pathname;
  const { claims, update } = useContext(AuthContext);
  const user = claims?.find((c) => c.key === "user");
  const [isExitOpen, setIsExitOpen] = useState(false);
  const [openMenus, setOpenMenus] = useState<Record<string, boolean>>({});
  const auxPath = path.split("/");
  const currentPath = "/" + auxPath[2];

  const handleLogout = async () => {
    logout();
    update([]);
    navigate("/auth");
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
  console.log(userRole);
  const navItems =
    userRole === "administrador"
      ? [...baseNavItems, ...adminNavItems]
      : userRole === "seguimiento"
        ? seguimientoNavItems
        : baseNavItems;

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
              {navItems.map((item) =>
                item.children ? (
                  <SidebarMenuItem
                    key={item.title}
                    className={
                      !collapsed
                        ? "px-3 py-2 hover:bg-muted hover:text-foreground transition-all duration-200"
                        : "py-3 hover:bg-muted hover:text-foreground transition-all duration-200"
                    }
                  >
                    <SidebarMenuButton
                      tooltip={item.title}
                      className="text-1xl font-semibold flex items-center gap-3 w-full transition-all duration-200"
                      onClick={() =>
                        setOpenMenus((prev) => ({
                          ...prev,
                          [item.title]: !prev[item.title],
                        }))
                      }
                    >
                      <item.icon className="h-10 w-10 transition-all duration-200" />
                      {!collapsed && (
                        <>
                          <span className="flex-1 animate-in fade-in-50 slide-in-from-left-2 duration-200">
                            {item.title}
                          </span>
                          <ChevronDown
                            className={`h-4 w-4 transition-transform duration-200 ${
                              openMenus[item.title] ? "rotate-180" : ""
                            }`}
                          />
                        </>
                      )}
                    </SidebarMenuButton>
                    {openMenus[item.title] && (
                      <SidebarMenuSub>
                        {item.children.map((child) => (
                          <SidebarMenuSubItem key={child.title}>
                            <SidebarMenuSubButton
                              asChild
                              isActive={path.startsWith(child.url)}
                            >
                              <NavLink
                                className={`${
                                  path === "/agenda" + child.url
                                    ? getNavCls({ isActive: true })
                                    : "hover:bg-muted text-muted-foreground hover:text-foreground"
                                } transition-all duration-200 hover:translate-x-1`}
                                to={child.url}
                              >
                                <child.icon className="h-4 w-4" />
                                <span>{child.title}</span>
                              </NavLink>
                            </SidebarMenuSubButton>
                          </SidebarMenuSubItem>
                        ))}
                      </SidebarMenuSub>
                    )}
                  </SidebarMenuItem>
                ) : (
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
                ),
              )}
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
