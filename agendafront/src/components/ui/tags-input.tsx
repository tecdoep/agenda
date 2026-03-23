"use client";

import { Check, X } from "lucide-react";
import * as React from "react";

import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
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
import { cn } from "@/lib/utils";

interface TagOption {
  value: string;
  label: string;
}

interface TagsInputProps {
  value?: string[];
  onChange?: (tags: string[]) => void;
  options?: TagOption[];
  placeholder?: string;
  className?: string;
  maxTags?: number;
  allowDuplicates?: boolean;
  allowCustom?: boolean;
}

export function TagsInput({
  value = [],
  onChange,
  options = [],
  placeholder = "Seleccionar tags...",
  className,
  maxTags,
  allowDuplicates = false,
  allowCustom = false,
}: TagsInputProps) {
  const [open, setOpen] = React.useState(false);
  const [search, setSearch] = React.useState("");
  const [tags, setTags] = React.useState<string[]>(value);

  // Sincronizar con prop value
  React.useEffect(() => {
    setTags(value);
  }, [value]);

  // Filtrar opciones disponibles (excluir las ya seleccionadas)
  const availableOptions = React.useMemo(() => {
    const filteredOptions = allowDuplicates
      ? options
      : options.filter((option) => !tags.includes(option.value));

    return filteredOptions.filter((option) =>
      option.label.toLowerCase().includes(search.toLowerCase()),
    );
  }, [options, tags, search, allowDuplicates]);

  const addTag = (tagValue: string) => {
    // Verificar duplicados
    if (!allowDuplicates && tags.includes(tagValue)) return;

    // Verificar límite máximo
    if (maxTags && tags.length >= maxTags) return;

    const newTags = [...tags, tagValue];
    setTags(newTags);
    onChange?.(newTags);
    setSearch("");
  };

  const removeTag = (indexToRemove: number) => {
    const newTags = tags.filter((_, index) => index !== indexToRemove);
    setTags(newTags);
    onChange?.(newTags);
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === "Enter" && allowCustom && search.trim()) {
      e.preventDefault();
      addTag(search.trim());
      setOpen(false);
    }
  };

  const getTagLabel = (tagValue: string) => {
    const option = options.find((opt) => opt.value === tagValue);
    return option?.label || tagValue;
  };

  const comboboxId = React.useId();

  return (
    <div className={cn("space-y-2", className)}>
      {/* Tags seleccionados */}
      {tags.length > 0 && (
        <div className="flex flex-wrap gap-2">
          {tags.map((tag, index) => (
            <Badge
              key={index}
              variant="secondary"
              className="flex items-center gap-1 px-2 py-1"
            >
              <span>{getTagLabel(tag)}</span>
              <Button
                variant="ghost"
                size="sm"
                className="p-0 w-4 h-4 hover:bg-destructive hover:text-destructive-foreground"
                onClick={(e) => {
                  e.stopPropagation();
                  removeTag(index);
                }}
              >
                <X className="h-3 w-3" />
              </Button>
            </Badge>
          ))}
        </div>
      )}

      {/* Selector de nuevos tags */}
      {(!maxTags || tags.length < maxTags) && (
        <Popover open={open} onOpenChange={setOpen}>
          <PopoverTrigger asChild>
            <Button
              variant="outline"
              role="combobox"
              aria-expanded={open}
              aria-controls={comboboxId}
              className="w-full justify-start text-left font-normal"
            >
              {placeholder}
            </Button>
          </PopoverTrigger>
          <PopoverContent className="w-full p-0" align="start">
            <Command id={comboboxId}>
              <CommandInput
                placeholder="Buscar tags..."
                value={search}
                onValueChange={setSearch}
                onKeyDown={handleKeyDown}
              />
              <CommandList>
                <CommandEmpty>
                  {allowCustom && search.trim() ? (
                    <div className="p-2">
                      <Button
                        variant="ghost"
                        className="w-full justify-start"
                        onClick={() => {
                          addTag(search.trim());
                          setOpen(false);
                        }}
                      >
                        Crear "{search.trim()}"
                      </Button>
                    </div>
                  ) : (
                    "No se encontraron tags."
                  )}
                </CommandEmpty>
                <CommandGroup>
                  {availableOptions.map((option) => (
                    <CommandItem
                      key={option.value}
                      value={option.value}
                      onSelect={() => {
                        addTag(option.value);
                        setOpen(false);
                      }}
                    >
                      <Check
                        className={cn(
                          "mr-2 h-4 w-4",
                          tags.includes(option.value)
                            ? "opacity-100"
                            : "opacity-0",
                        )}
                      />
                      {option.label}
                    </CommandItem>
                  ))}
                </CommandGroup>
              </CommandList>
            </Command>
          </PopoverContent>
        </Popover>
      )}

      {maxTags && tags.length >= maxTags && (
        <p className="text-xs text-muted-foreground">
          Máximo {maxTags} tags alcanzado
        </p>
      )}
    </div>
  );
}
