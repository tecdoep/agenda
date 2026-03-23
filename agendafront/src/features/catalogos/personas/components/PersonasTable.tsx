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
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@/components/ui/tooltip";
import type { TipoPersona } from "@/types/EventoModel";
import {
  createColumnHelper,
  flexRender,
  getCoreRowModel,
  getSortedRowModel,
  useReactTable,
  type SortingState,
} from "@tanstack/react-table";
import {
  ArrowUpDown,
  ChevronDown,
  ChevronUp,
  Edit2Icon,
  PackageOpen,
  Trash2Icon,
} from "lucide-react";
import { memo, useMemo, useState } from "react";

interface Props {
  data: TipoPersona[];
  isLoading: boolean;
  onEdit: (tipoPersona: TipoPersona) => void;
  onDelete: (tipoPersona: TipoPersona) => void;
  paginationLoading?: boolean;
}
const columnHelper = createColumnHelper<TipoPersona>();
const PersonasTable = ({
  data,
  isLoading,
  onEdit,
  onDelete,
  paginationLoading = false,
}: Props) => {
  const [sorting, setSorting] = useState<SortingState>([]);

  const columns = useMemo(
    () => [
      columnHelper.accessor("id", {
        header: "ID",
        size: 80,
        cell: (info) => (
          <Badge variant="outline" className="font-mono text-xs">
            #{info.getValue()}
          </Badge>
        ),
      }),
      columnHelper.accessor("nombre", {
        header: "Nombre",
        size: undefined,
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      columnHelper.display({
        id: "acciones",
        header: () => (
          <span className="w-full text-center block">Acciones</span>
        ),
        size: 120,
        enableSorting: false,
        cell: ({ row }) => (
          <div className="flex items-center justify-center gap-1">
            <Tooltip>
              <TooltipTrigger asChild>
                <Button
                  size="icon"
                  variant="ghost"
                  className="h-8 w-8 text-blue-600 hover:text-blue-800 hover:bg-blue-50"
                  onClick={() => onEdit(row.original)}
                >
                  <Edit2Icon className="h-4 w-4" />
                </Button>
              </TooltipTrigger>
              <TooltipContent>Editar</TooltipContent>
            </Tooltip>
            <Tooltip>
              <TooltipTrigger asChild>
                <Button
                  size="icon"
                  variant="ghost"
                  className="h-8 w-8 text-red-600 hover:text-red-800 hover:bg-red-50"
                  onClick={() => onDelete(row.original)}
                >
                  <Trash2Icon className="h-4 w-4" />
                </Button>
              </TooltipTrigger>
              <TooltipContent>Eliminar</TooltipContent>
            </Tooltip>
          </div>
        ),
      }),
    ],
    [onEdit, onDelete],
  );

  const table = useReactTable({
    data,
    columns,
    state: { sorting },
    onSortingChange: setSorting,
    getCoreRowModel: getCoreRowModel(),
    getSortedRowModel: getSortedRowModel(),
  });

  if (isLoading || paginationLoading) {
    return (
      <TableSkeleton
        rowCount={5}
        colCount={3}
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
            <p className="text-sm">No hay apoyos registrados aún.</p>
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
      <div className="flex items-center justify-between border-t bg-muted/30 px-4 py-2.5">
        <p className="text-xs text-muted-foreground">
          {data.length} {data.length === 1 ? "registro" : "registros"}
        </p>
      </div>
    </div>
  );
};

export default memo(PersonasTable);
