import AuthContext from "@/context/AuthContext";
import { useContext } from "react";
import { Navigate } from "react-router-dom";

interface AdminRouteProps {
  children: React.ReactNode;
}

export function AdminRoute({ children }: AdminRouteProps) {
  const { claims } = useContext(AuthContext);
  const rolClaim = claims?.find((claim) => claim.key === "rol");
  const userRole = rolClaim?.value.toLowerCase();

  if (userRole !== "admin") {
    return <Navigate to="/dashboard" replace />;
  }

  return <>{children}</>;
}
