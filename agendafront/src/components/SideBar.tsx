import { Calendar, LayoutDashboard, FileText, LogOut, Menu, Search } from "lucide-react";
import { NavLink } from "react-router-dom";
import {
    Sidebar,
    SidebarContent,
    SidebarGroup,
    SidebarGroupContent,
    SidebarGroupLabel,
    SidebarMenu,
    SidebarMenuButton,
    SidebarMenuItem,
    SidebarTrigger,
    useSidebar,
} from "@/components/ui/sidebar";
import { supabase } from "@/integrations/supabase/client";
import { useNavigate } from "react-router-dom";
import { toast } from "sonner";

const navItems = [
    { title: "Dashboard", url: "/dashboard", icon: LayoutDashboard },
    { title: "Calendario", url: "/calendar", icon: Calendar },
    { title: "Buscar", url: "/search", icon: Search },
    { title: "Reportes", url: "/reports", icon: FileText },
];

export function AppSidebar() {
    const { state } = useSidebar();
    const navigate = useNavigate();
    const collapsed = state === "collapsed";

    const handleLogout = async () => {
        const { error } = await supabase.auth.signOut();
        if (error) {
            toast.error("Error al cerrar sesión");
        } else {
            navigate("/auth");
            toast.success("Sesión cerrada exitosamente");
        }
    };

    const getNavCls = ({ isActive }: { isActive: boolean }) =>
        isActive
            ? "bg-primary/10 text-primary font-medium border-l-2 border-primary"
            : "hover:bg-muted/50 text-muted-foreground hover:text-foreground";

    return (
        <Sidebar collapsible="icon" className="border-r border-border/50">
            <div className="p-4 border-b border-border/50 flex items-center justify-between">
                {!collapsed && (
                    <h1 className="text-xl font-bold bg-gradient-to-r from-primary to-accent bg-clip-text text-transparent">
                        Mi Agenda
                    </h1>
                )}
                <SidebarTrigger>
                    <Menu className="h-5 w-5" />
                </SidebarTrigger>
            </div>

            <SidebarContent>
                <SidebarGroup>
                    <SidebarGroupLabel className={collapsed ? "sr-only" : ""}>
                        Navegación
                    </SidebarGroupLabel>
                    <SidebarGroupContent>
                        <SidebarMenu>
                            {navItems.map((item) => (
                                <SidebarMenuItem key={item.title}>
                                    <SidebarMenuButton asChild tooltip={item.title}>
                                        <NavLink to={item.url} className={getNavCls}>
                                            <item.icon className="h-5 w-5" />
                                            {!collapsed && <span>{item.title}</span>}
                                        </NavLink>
                                    </SidebarMenuButton>
                                </SidebarMenuItem>
                            ))}
                        </SidebarMenu>
                    </SidebarGroupContent>
                </SidebarGroup>

                <div className="mt-auto p-4 border-t border-border/50">
                    <SidebarMenuButton
                        onClick={handleLogout}
                        tooltip="Cerrar sesión"
                        className="w-full hover:bg-destructive/10 hover:text-destructive"
                    >
                        <LogOut className="h-5 w-5" />
                        {!collapsed && <span>Cerrar sesión</span>}
                    </SidebarMenuButton>
                </div>
            </SidebarContent>
        </Sidebar>
    );
}
