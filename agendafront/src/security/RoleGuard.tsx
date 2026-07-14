import AuthContext from "@/context/AuthContext";
import { useContext } from "react";
import { Navigate } from "react-router-dom";

interface RoleGuardProps {
  children: React.ReactNode;
  allowedRoles?: string[];
  blockedRoles?: string[];
  fallbackPath?: string;
}

export function RoleGuard({
  children,
  allowedRoles,
  blockedRoles,
  fallbackPath = "/404",
}: RoleGuardProps) {
  const { claims } = useContext(AuthContext);
  const rolClaim = claims?.find((claim) => claim.key === "rol");
  const userRole = rolClaim?.value.toLowerCase();

  if (!userRole) {
    return <Navigate to={fallbackPath} replace />;
  }

  if (allowedRoles) {
    if (!allowedRoles.includes(userRole)) {
      return <Navigate to={fallbackPath} replace />;
    }
    return <>{children}</>;
  }

  if (blockedRoles) {
    if (blockedRoles.includes(userRole)) {
      return <Navigate to={fallbackPath} replace />;
    }
    return <>{children}</>;
  }

  return <>{children}</>;
}
