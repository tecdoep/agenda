import { Card, CardContent, CardHeader } from "@/components/ui/card";
import { Skeleton } from "@/components/ui/skeleton";

interface Props {
  columnas?: number;
  filas?: number;
}


export function CardSkeleton({ columnas, filas }: Props) {
  return (
    <>
      {/* Cards de listado de eventos skeleton */}
      <div
        className={`grid gap-6 ${columnas ? "md:grid-cols-" + columnas : "md:grid-cols-1"}`}
      >
        {Array.from({ length: filas ?? 1 }).map((_, i) => (
          <Card key={i} className="shadow-md border-l-4">
            <CardHeader className="pb-3">
              <div className="flex items-center gap-4">
                <Skeleton className="h-5 w-5 rounded-full" />
                <Skeleton className="h-5 w-36" />
                <Skeleton className="h-4 w-16" />
              </div>
              <Skeleton className="h-4 w-32" />
            </CardHeader>
            <CardContent className="space-y-3">
              {Array.from({ length: 3 }).map((_, j) => (
                <div key={j} className="flex items-center gap-3 p-3">
                  <Skeleton className="h-10 w-1 rounded-full" />
                  <div className="flex-1 space-y-2">
                    <Skeleton className="h-4 w-full" />
                    <div className="flex items-center space-x-3">
                      <div className="flex items-center">
                        <Skeleton className="h-3 w-3 rounded-full mr-1" />
                        <Skeleton className="h-3 w-12" />
                      </div>
                      <div className="flex items-center">
                        <Skeleton className="h-3 w-3 rounded-full mr-1" />
                        <Skeleton className="h-3 w-20" />
                      </div>
                    </div>
                  </div>
                </div>
              ))}
            </CardContent>
          </Card>
        ))}
      </div>
    </>
  );
}
