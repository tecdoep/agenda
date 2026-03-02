import { Suspense } from "react";
import { LoadingSpinner } from "./ui/loading-spinner";

interface LazyRouteProps {
  children: React.ReactNode;
}

export function LazyRoute({ children }: LazyRouteProps) {
  return <Suspense fallback={<LoadingSpinner />}>{children}</Suspense>;
}
