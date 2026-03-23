// components/skeleton/TableSkeleton.tsx
import { Skeleton } from "@/components/ui/skeleton";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import React from "react";

export interface TableSkeletonProps {
  /**
   * Número de filas a mostrar
   */
  rowCount?: number;
  /**
   * Número de columnas a mostrar
   */
  colCount?: number;
  /**
   * Si muestra los encabezados de la tabla
   */
  showHeader?: boolean;
  /**
   * Clases adicionales para personalizar
   */
  className?: string;
  /**
   * Variante del skeleton (puede extenderse)
   */
  variant?: "default" | "with-avatar" | "with-actions";
}

const TableSkeleton = ({
  rowCount = 5,
  colCount = 6,
  showHeader = true,
  className = "",
  variant = "default",
}: TableSkeletonProps) => {
  // Determinar el ancho de cada columna basado en el variant
  const getColumnWidth = (colIndex: number): string => {
    if (variant === "with-avatar") {
      const widths = ["w-1/4", "w-1/6", "w-1/6", "w-1/6", "w-1/6", "w-1/6"];
      return widths[colIndex] || "w-auto";
    }
    return "w-auto";
  };

  return (
    <div className={`border rounded-md border-ld overflow-hidden ${className}`}>
      <Table>
        {showHeader && (
          <TableHeader>
            <TableRow>
              {Array.from({ length: colCount }).map((_, index) => (
                <TableHead key={index} className={getColumnWidth(index)}>
                  <Skeleton className="h-4 w-3/4" />
                </TableHead>
              ))}
            </TableRow>
          </TableHeader>
        )}
        <TableBody>
          {Array.from({ length: rowCount }).map((_, rowIndex) => (
            <TableRow key={rowIndex}>
              {Array.from({ length: colCount }).map((_, colIndex) => (
                <TableCell key={colIndex}>
                  <TableSkeletonCell
                    rowIndex={rowIndex}
                    colIndex={colIndex}
                    variant={variant}
                  />
                </TableCell>
              ))}
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </div>
  );
};

// Componente interno para renderizar celdas según el variant
interface TableSkeletonCellProps {
  rowIndex: number;
  colIndex: number;
  variant: TableSkeletonProps["variant"];
}

const TableSkeletonCell: React.FC<TableSkeletonCellProps> = ({
  colIndex,
  variant,
}) => {
  if (variant === "with-avatar" && colIndex === 0) {
    // Primera columna con avatar
    return (
      <div className="flex gap-3 items-center">
        <Skeleton className="h-10 w-10 rounded-full" />
        <div className="space-y-2">
          <Skeleton className="h-4 w-32" />
          <Skeleton className="h-3 w-24" />
        </div>
      </div>
    );
  }

  if (variant === "with-actions" && colIndex === 5) {
    // Columna de acciones
    return (
      <div className="flex items-center justify-center gap-2">
        <Skeleton className="h-8 w-8 rounded-full" />
        <Skeleton className="h-8 w-8 rounded-full" />
      </div>
    );
  }

  // Celda por defecto
  return <Skeleton className="h-4 w-3/4" />;
};

export default TableSkeleton;
