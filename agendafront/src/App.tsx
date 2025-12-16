import { Toaster } from "@/components/ui/sonner";
import { TooltipProvider } from "@/components/ui/tooltip";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import { RouterProvider } from "react-router";
import AuthContext from "./context/AuthContext";
import type Claim from "./context/Claim";
import { getClaims } from "./context/Jwt";
import router from "./routes/Router";

const queryClient = new QueryClient();

const App = () => {
  const [claims, setClaims] = useState<Claim[]>([]);

  function update(claims: Claim[]) {
    setClaims(claims);
  }

  useEffect(() => {
    setClaims(getClaims());
  }, []);

  return (
    <AuthContext.Provider value={{ claims, update }}>
      <QueryClientProvider client={queryClient}>
        <TooltipProvider>
          <Toaster position="top-center" richColors />
          <RouterProvider router={router} />
        </TooltipProvider>
      </QueryClientProvider>
    </AuthContext.Provider>
  );
};

export default App;
