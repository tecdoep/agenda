"use client";

import { Check, ChevronDown, Search } from "lucide-react";
import * as React from "react";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Checkbox } from "@/components/ui/checkbox";
import {
  Command,
  CommandEmpty,
  CommandGroup,
  CommandInput,
  CommandItem,
  CommandList,
} from "@/components/ui/command";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "@/components/ui/popover";
import { Separator } from "@/components/ui/separator";
import { cn } from "@/lib/utils";
import { useEffect, useState } from "react";

interface MultiSelectOption {
  value: string;
  label: string;
  disabled?: boolean;
}

interface MultiSelectComboboxProps {
  options: MultiSelectOption[];
  value?: string[];
  onChange?: (value: string[]) => void;
  placeholder?: string;
  searchPlaceholder?: string;
  className?: string;
  disabled?: boolean;
  showBadges?: boolean;
  maxBadges?: number;
  maxLabels?: number;
  selectAll?: boolean;
}

export function MultiSelectCombobox({
  options = [],
  value = [],
  onChange,
  placeholder = "Seleccionar elementos...",
  searchPlaceholder = "Buscar...",
  className,
  disabled = false,
  showBadges = true,
  maxBadges = 3,
  maxLabels = 1,
  selectAll = false,
}: MultiSelectComboboxProps) {
  const [open, setOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [hasInitialSelection, setHasInitialSelection] = useState(false);

  useEffect(() => {
    if (
      selectAll &&
      options.length > 0 &&
      value.length === 0 &&
      !hasInitialSelection
    ) {
      const availableValues = options
        .filter((option) => !option.disabled)
        .map((option) => option.value);
      if (availableValues.length > 0) {
        onChange?.(availableValues);
        setHasInitialSelection(true);
      }
    }
  }, [selectAll, options, value.length, onChange, hasInitialSelection]);

  useEffect(() => {
    if (!selectAll) {
      setHasInitialSelection(false);
    }
  }, [selectAll]);

  const filteredOptions = React.useMemo(() => {
    return options.filter((option) =>
      option.label.toLowerCase().includes(search.toLowerCase()),
    );
  }, [options, search]);

  const availableOptions = filteredOptions.filter((option) => !option.disabled);
  const isAllSelected =
    availableOptions.length > 0 &&
    availableOptions.every((option) => value.includes(option.value));

  const isSomeSelected = availableOptions.some((option) =>
    value.includes(option.value),
  );

  const handleSelectAll = () => {
    if (isAllSelected) {
      const newValue = value.filter(
        (v) => !availableOptions.some((option) => option.value === v),
      );
      onChange?.(newValue);
    } else {
      const allValues = availableOptions.map((option) => option.value);
      const newValue = [...new Set([...value, ...allValues])];
      onChange?.(newValue);
    }
  };

  const handleToggleOption = (optionValue: string) => {
    const newValue = value.includes(optionValue)
      ? value.filter((v) => v !== optionValue)
      : [...value, optionValue];
    onChange?.(newValue);
  };

  const handleRemoveBadge = (optionValue: string) => {
    const newValue = value.filter((v) => v !== optionValue);
    onChange?.(newValue);
  };

  const getSelectedLabels = React.useCallback(() => {
    return value
      .map((v) => options.find((option) => option.value === v)?.label)
      .filter(Boolean) as string[];
  }, [value, options]);

  const selectedCount = value.length;

  const displayText = React.useMemo(() => {
    if (selectedCount === 0) return placeholder;
    if (selectedCount <= maxLabels) {
      const labels = getSelectedLabels();
      return labels.length > 0 ? labels.join(", ") : placeholder;
    }
    return `${selectedCount} elemento${
      selectedCount > 1 ? "s" : ""
    } seleccionado${selectedCount > 1 ? "s" : ""}`;
  }, [selectedCount, placeholder, getSelectedLabels, maxLabels]);

  const comboboxId = React.useId();

  return (
    <div className={cn("space-y-2", className)}>
      {/* Badges de elementos seleccionados */}
      {showBadges && selectedCount > 0 && (
        <div className="flex flex-wrap gap-1">
          {getSelectedLabels()
            .slice(0, maxBadges)
            .map((label, index) => {
              const option = options.find((opt) => opt.label === label);
              return (
                <Badge
                  key={option?.value || index}
                  variant="secondary"
                  className="text-xs"
                >
                  {label}
                  <button
                    className="ml-1 ring-offset-background rounded-full outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2"
                    onClick={(e) => {
                      e.stopPropagation();
                      if (option) handleRemoveBadge(option.value);
                    }}
                  >
                    <Check className="h-3 w-3" />
                  </button>
                </Badge>
              );
            })}
          {selectedCount > maxBadges && (
            <Badge variant="secondary" className="text-xs">
              +{selectedCount - maxBadges} más
            </Badge>
          )}
        </div>
      )}

      {/* Combobox principal */}
      <Popover open={open} onOpenChange={setOpen}>
        <PopoverTrigger asChild>
          <Button
            variant="outline"
            role="combobox"
            aria-expanded={open}
            aria-controls={comboboxId}
            className="w-full justify-between text-left font-normal h-10"
            disabled={disabled}
          >
            <span className="truncate">{displayText}</span>
            <ChevronDown className="ml-2 h-4 w-4 shrink-0 opacity-50" />
          </Button>
        </PopoverTrigger>

        <PopoverContent
          className="w-full p-0"
          align="start"
          onWheel={(e) => e.stopPropagation()}
        >
          <Command id={comboboxId}>
            <div className="flex items-center border-b px-3">
              <Search className="mr-2 h-4 w-4 shrink-0 opacity-50" />
              <CommandInput
                placeholder={searchPlaceholder}
                value={search}
                onValueChange={setSearch}
                className="border-0 focus:ring-0"
              />
            </div>

            <CommandList className="max-h-[300px] overflow-y-auto scroll-smooth [&::-webkit-scrollbar]:w-2 [&::-webkit-scrollbar-track]:bg-gray-100 [&::-webkit-scrollbar-thumb]:bg-gray-300 [&::-webkit-scrollbar-thumb]:rounded-full">
              <CommandEmpty>No se encontraron elementos.</CommandEmpty>

              <CommandGroup>
                {/* Opción de Seleccionar/Deseleccionar todo */}
                {filteredOptions.length > 0 && availableOptions.length > 0 && (
                  <>
                    <CommandItem
                      value={
                        isAllSelected
                          ? "deseleccionar todo"
                          : "seleccionar todo"
                      }
                      onSelect={handleSelectAll}
                      className="cursor-pointer"
                    >
                      <Checkbox
                        checked={
                          isAllSelected
                            ? true
                            : isSomeSelected
                              ? "indeterminate"
                              : false
                        }
                        className="mr-2"
                      />
                      <span className="font-medium">
                        {isAllSelected
                          ? "Deseleccionar todo"
                          : "Seleccionar todo"}
                      </span>
                    </CommandItem>
                    <Separator className="my-1" />
                  </>
                )}

                {/* Opciones individuales */}
                {filteredOptions.map((option) => {
                  const isSelected = value.includes(option.value);
                  return (
                    <CommandItem
                      key={option.value}
                      value={option.label}
                      onSelect={() => handleToggleOption(option.value)}
                      disabled={option.disabled}
                      className={cn(
                        "cursor-pointer",
                        isSelected && "bg-accent/50",
                      )}
                    >
                      <Checkbox
                        checked={isSelected}
                        className="mr-2"
                        disabled={option.disabled}
                      />
                      <span
                        className={cn(
                          "flex-1",
                          option.disabled && "text-muted-foreground",
                          isSelected && "font-medium",
                        )}
                      >
                        {option.label}
                      </span>
                      {isSelected && (
                        <Check className="ml-2 h-4 w-4 text-primary" />
                      )}
                    </CommandItem>
                  );
                })}
              </CommandGroup>
            </CommandList>
          </Command>
        </PopoverContent>
      </Popover>
    </div>
  );
}
