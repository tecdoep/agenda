import TableSkeleton from "@/components/TableSkeleton";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import type { EventSeguimiento } from "@/types/EventoModel";
import {
  createColumnHelper,
  flexRender,
  getCoreRowModel,
  getPaginationRowModel,
  getSortedRowModel,
  useReactTable,
  type SortingState,
} from "@tanstack/react-table";
import { ArrowUpDown, ChevronDown, ChevronUp, PackageOpen } from "lucide-react";
import { memo, useMemo, useState } from "react";

interface Props {
  data: EventSeguimiento[];
  isLoading: boolean;
  paginationLoading?: boolean;
}
const columnHelper = createColumnHelper<EventSeguimiento>();
const SeguimientosTable = ({
  data,
  isLoading,
  paginationLoading = false,
}: Props) => {
  const [sorting, setSorting] = useState<SortingState>([]);
  const [pagination, setPagination] = useState({
    pageIndex: 0,
    pageSize: 10,
  });

  const estatusColor = (status: number) => {
    switch (status) {
      case 1:
        return "bg-blue-100 text-blue-700 px-3";
      case 2:
        return "bg-amber-100 text-amber-700 px-3";
      case 3:
        return "bg-green-100 text-green-700 px-3";
      default:
        return "bg-gray-500";
    }
  };

  const columns = useMemo(
    () => [
      columnHelper.accessor("idEvento", {
        header: "ID",
        size: 80,
        cell: (info) => (
          <Badge variant="outline" className="font-mono text-xs">
            #{info.getValue()}
          </Badge>
        ),
      }),
      columnHelper.accessor("nombreEvento", {
        header: "Evento",
        size: undefined,
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      columnHelper.accessor("fecha", {
        header: "Fecha",
        size: undefined,
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      columnHelper.accessor("funcionarioResponsable", {
        header: "Asignado a",
        size: undefined,
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      columnHelper.accessor("municipio", {
        header: "Municipio",
        size: undefined,
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      columnHelper.accessor("nombreEstatusSeguimiento", {
        header: "Estatus",
        size: undefined,
        cell: (info) => (
          <span className="font-medium">
            <Badge
              className={estatusColor(info.row.original.idEstatusSeguimiento)}
            >
              {info.getValue()}
            </Badge>
          </span>
        ),
      }),
    ],
    [],
  );

  const table = useReactTable({
    data,
    columns,
    state: { sorting, pagination },
    onSortingChange: setSorting,
    onPaginationChange: setPagination,
    getCoreRowModel: getCoreRowModel(),
    getSortedRowModel: getSortedRowModel(),
    getPaginationRowModel: getPaginationRowModel(),
  });

  if (isLoading || paginationLoading) {
    return (
      <TableSkeleton
        rowCount={5}
        colCount={6}
        variant="with-avatar"
        className="mb-4"
      />
    );
  }

  if (data.length === 0) {
    return (
      <div className="border rounded-lg overflow-hidden">
        <div className="flex flex-col justify-center items-center h-48 gap-3 text-muted-foreground">
          <PackageOpen className="w-10 h-10 stroke-[1.5]" />
          <div className="text-center">
            <p className="font-medium">Sin registros</p>
            <p className="text-sm">No hay seguimientos disponibles.</p>
          </div>
        </div>
      </div>
    );
  }

  const SortIcon = ({ columnId }: { columnId: string }) => {
    const column = table.getColumn(columnId);
    if (!column?.getCanSort()) return null;
    const sorted = column.getIsSorted();
    if (sorted === "asc") return <ChevronUp className="h-4 w-4" />;
    if (sorted === "desc") return <ChevronDown className="h-4 w-4" />;
    return <ArrowUpDown className="h-3.5 w-3.5 text-muted-foreground/50" />;
  };

  return (
    <div className="rounded-lg border shadow-sm">
      <Table className="table-fixed w-full">
        <TableHeader>
          {table.getHeaderGroups().map((headerGroup) => (
            <TableRow
              key={headerGroup.id}
              className="bg-muted/40 hover:bg-muted/40"
            >
              {headerGroup.headers.map((header) => {
                const width = header.column.columnDef.size;
                return (
                  <TableHead
                    key={header.id}
                    style={width ? { width: `${width}px` } : undefined}
                    className={`h-11 px-4 text-xs font-semibold uppercase tracking-wider text-muted-foreground ${
                      header.column.getCanSort()
                        ? "cursor-pointer select-none hover:text-foreground transition-colors"
                        : ""
                    }`}
                    onClick={header.column.getToggleSortingHandler()}
                  >
                    <div className="flex items-center gap-1.5">
                      {header.isPlaceholder
                        ? null
                        : flexRender(
                            header.column.columnDef.header,
                            header.getContext(),
                          )}
                      {header.column.getCanSort() && (
                        <SortIcon columnId={header.column.id} />
                      )}
                    </div>
                  </TableHead>
                );
              })}
            </TableRow>
          ))}
        </TableHeader>
        <TableBody>
          {table.getRowModel().rows.map((row, i) => (
            <TableRow
              key={row.id}
              className={`transition-colors ${
                i % 2 === 0 ? "bg-background" : "bg-muted/20"
              }`}
            >
              {row.getVisibleCells().map((cell) => (
                <TableCell key={cell.id} className="px-4 py-3">
                  {flexRender(cell.column.columnDef.cell, cell.getContext())}
                </TableCell>
              ))}
            </TableRow>
          ))}
        </TableBody>
      </Table>
      <div className="flex items-center justify-end gap-2 py-4">
        <Button
          variant="outline"
          onClick={() => table.previousPage()}
          disabled={!table.getCanPreviousPage()}
        >
          Anterior
        </Button>

        <span>
          Página <strong>{table.getState().pagination.pageIndex + 1}</strong> de{" "}
          <strong>{table.getPageCount()}</strong>
        </span>

        <Button
          variant="outline"
          onClick={() => table.nextPage()}
          disabled={!table.getCanNextPage()}
        >
          Siguiente
        </Button>
      </div>
      <div className="flex items-center justify-between border-t bg-muted/30 px-4 py-2.5">
        <p className="text-xs text-muted-foreground">
          {data.length} {data.length === 1 ? "registro" : "registros"}
        </p>
      </div>
    </div>
  );
};

export default memo(SeguimientosTable);
