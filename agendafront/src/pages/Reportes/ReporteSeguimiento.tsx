import { useState } from "react";

import { Button } from "@/components/ui/button";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { format } from "date-fns";
import { es } from "date-fns/locale";
import {
  Calendar as CalendarIcon,
  Columns,
  RefreshCcw,
  Search as SearchIcon,
  Sheet,
  User,
} from "lucide-react";

import { Calendar } from "@/components/ui/calendar";
import { Combobox } from "@/components/ui/combobox";
import { Label } from "@/components/ui/label";
import { MultiSelectCombobox } from "@/components/ui/multi-select-combobox";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "@/components/ui/popover";
import SeguimientosTable from "@/features/reportes/SeguimientosTable";
import { useLocationData } from "@/hooks/useLocationData";
import { cn } from "@/lib/utils";

export default function ReporteSeguimiento() {
  const {
    estados,
    municipios,
    funcionariosAuth: funcionarios,
  } = useLocationData();

  const [searchText, setSearchText] = useState("");
  const [startDate, setStartDate] = useState<Date | undefined>();
  const [endDate, setEndDate] = useState<Date | undefined>();
  const [selectedMunicipios, setSelectedMunicipios] = useState<string[]>([]);
  const [selectedEstado, setSelectedEstado] = useState<string>("");
  const [selectedFuncionarios, setSelectedFuncionarios] = useState<string[]>(
    [],
  );

  //const { isLoading, data} = useSeguimientoAsignadoData();
  //setEvents(eventos.data || []);

  const clearFilters = () => {
    setSearchText("");
    setStartDate(undefined);
    setEndDate(undefined);
    setSelectedMunicipios([]);
    setSelectedEstado("");
    setSelectedFuncionarios([]);
  };

  return (
    <div className="p-6 space-y-4">
      <Card className="shadow-md">
        <CardHeader>
          <CardTitle className="flex items-center gap-2 text-3xl font-bold">
            Reporte de Seguimientos
          </CardTitle>
          <CardDescription>
            Consulta y descarga de reportes de seguimientos de eventos
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="gap-4  grid md:grid-cols-4">
            <div className="space-y-2">
              <Label className="text-sm font-medium">Buscar por texto</Label>
              <div className="relative">
                <SearchIcon className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-muted-foreground" />
                <Input
                  placeholder="Buscar en título, descripción, ubicación o categoría..."
                  value={searchText}
                  onChange={(e) => setSearchText(e.target.value)}
                  className="pl-10"
                />
              </div>
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Desde</Label>
              <Popover>
                <PopoverTrigger asChild>
                  <Button
                    variant="outline"
                    className={cn(
                      "w-full justify-start text-left font-normal",
                      !startDate && "text-muted-foreground",
                    )}
                  >
                    <CalendarIcon className="mr-2 h-4 w-4" />
                    {startDate
                      ? format(startDate, "PPP", { locale: es })
                      : "Seleccionar fecha"}
                  </Button>
                </PopoverTrigger>
                <PopoverContent className="w-auto p-0" align="start">
                  <Calendar
                    mode="single"
                    selected={startDate}
                    onSelect={setStartDate}
                    initialFocus
                    className="pointer-events-auto"
                  />
                </PopoverContent>
              </Popover>
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Hasta</Label>
              <Popover>
                <PopoverTrigger asChild>
                  <Button
                    variant="outline"
                    className={cn(
                      "w-full justify-start text-left font-normal",
                      !endDate && "text-muted-foreground",
                    )}
                  >
                    <CalendarIcon className="mr-2 h-4 w-4" />
                    {endDate
                      ? format(endDate, "PPP", { locale: es })
                      : "Seleccionar fecha"}
                  </Button>
                </PopoverTrigger>
                <PopoverContent className="w-auto p-0" align="start">
                  <Calendar
                    mode="single"
                    selected={endDate}
                    onSelect={setEndDate}
                    initialFocus
                    className="pointer-events-auto"
                  />
                </PopoverContent>
              </Popover>
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">
                Estatus del Seguimiento
              </Label>
              <Combobox
                className="h-10"
                items={estados.map((e) => ({
                  value: e.idEstado.toString(),
                  label: e.estado,
                }))}
                defaultSelected={selectedEstado}
                placeholder="Selecciona un Estatus..."
              />
            </div>
          </div>

          <div className="grid gap-4 md:grid-cols-4">
            <div className="space-y-2">
              <Label className="text-sm font-medium">Estado</Label>
              <Combobox
                className="h-10"
                items={estados.map((e) => ({
                  value: e.idEstado.toString(),
                  label: e.estado,
                }))}
                defaultSelected={selectedEstado}
                placeholder="Selecciona un estado..."
                onValueChange={(value) => {
                  setSelectedEstado(value);
                  // Limpiar municipios cuando cambie el estado
                  setSelectedMunicipios([]);
                }}
              />
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Municipios</Label>
              <MultiSelectCombobox
                className="h-10"
                options={municipios.map((f) => ({
                  value: f.idMpio.toString(),
                  label: f.municipio || "",
                }))}
                placeholder="Buscar y seleccionar municipios..."
                searchPlaceholder="Escribir para buscar..."
                showBadges={false}
                maxLabels={5}
                selectAll={true}
                value={selectedMunicipios}
                onChange={setSelectedMunicipios}
              />
            </div>
            <div className="space-y-2">
              <Label className="text-sm font-medium">Responsable</Label>
              <MultiSelectCombobox
                className="h-10"
                options={funcionarios.map((f) => ({
                  value: f.idFuncionario.toString(),
                  label: f.nombreFuncionario || "",
                }))}
                placeholder="Buscar y seleccionar funcionarios..."
                searchPlaceholder="Escribir para buscar..."
                showBadges={false}
                maxLabels={5}
                value={selectedFuncionarios}
                onChange={setSelectedFuncionarios}
              />
            </div>
            <div className="flex flex-col gap-2 md:flex-row md:mt-8">
              <Button variant="default" className="w-full" onClick={() => {}}>
                <SearchIcon className="mr-2 h-4 w-4" />
                Filtrar
              </Button>
              <Button
                variant="outline"
                onClick={clearFilters}
                className="w-full"
              >
                <RefreshCcw className="mr-2 h-4 w-4" />
                Limpiar filtros
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>
      <div className="grid gap-6 md:grid-cols-4">
        {[1, 2, 3, 4].map(() => (
          <Card>
            <CardContent className="flex items-center md:flex-row gap-3">
              <User className="h-14 w-14 bg-blue-200 rounded-full p-3" />
              <div className="flex-1">
                <div className="text-lg">Total de asignados</div>
                <div className="text-2xl font-bold">{100}</div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
      <div className="flex flex-col gap-6">
        <Card>
          <CardHeader className="flex items-center justify-between">
            <CardTitle className="text-lg">Resultados</CardTitle>

            <div className="flex gap-2">
              <Button variant="outline" onClick={clearFilters}>
                <Sheet className="mr-2 h-4 w-4" />
                Exportar a Excel
              </Button>

              <Button variant="default" onClick={() => {}}>
                <Columns className="mr-2 h-4 w-4" />
                Columnas
              </Button>
            </div>
          </CardHeader>
          <CardContent className="flex items-center md:flex-row ">
            <SeguimientosTable data={[]} isLoading={false} />
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
