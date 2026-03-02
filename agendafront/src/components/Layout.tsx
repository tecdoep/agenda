import { AppSidebar } from "@/components/AppSideBar";
import { PageTransition } from "@/components/PageTransition";
import {
  SidebarProvider,
  SidebarTrigger,
  useSidebar,
} from "@/components/ui/sidebar";
import { Menu } from "lucide-react";
import type { FC } from "react";
import { Outlet, useLocation } from "react-router-dom";

// Mobile header component
function MobileHeader() {
  const { isMobile } = useSidebar();

  if (!isMobile) return null;

  return (
    <header className="flex items-center justify-between p-4 border-b border-border/50 bg-background/95 backdrop-blur supports-[backdrop-filter]:bg-background/60 md:hidden">
      <h1 className="text-xl font-bold bg-gradient-to-r from-primary to-accent bg-clip-text text-transparent">
        Mi Agenda
      </h1>
      <SidebarTrigger className="h-8 w-8">
        <Menu className="h-6 w-6" />
      </SidebarTrigger>
    </header>
  );
}

const Layout: FC = () => {
  const location = useLocation();

  return (
    <SidebarProvider>
      <div className="min-h-screen flex flex-col md:flex-row w-full bg-gradient-to-br from-background via-background to-muted/30">
        <AppSidebar />
        <div className="flex-1 flex flex-col overflow-hidden">
          <MobileHeader />
          <main className="flex-1 overflow-auto relative bg-[rgb(248,250,252)]/30">
            <PageTransition key={location.pathname}>
              <div className="min-h-full bg-muted ">
                <Outlet />
              </div>
            </PageTransition>
          </main>
        </div>
      </div>
    </SidebarProvider>
  );
};

export default Layout;
