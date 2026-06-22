import { Search } from "lucide-react";

import { ButtonGroup } from "@/components/ui/button-group";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { cn } from "@/lib/utils";

type SelectEntityFiltersProps = {
  searchId: string;
  searchButtonId: string;
  title: string;
  search: string;
  onSearchChange: (value: string) => void;
  onSearchSubmit: () => void;
  placeholder?: string;
  className?: string;
};

export function SelectEntityFilters({
  searchId,
  searchButtonId,
  title,
  search,
  onSearchChange,
  onSearchSubmit,
  placeholder = "",
  className,
}: Readonly<SelectEntityFiltersProps>) {
  return (
    <div className={cn("flex w-full items-center justify-between", className)}>
      <form
        className="w-full"
        onSubmit={(event) => {
          event.preventDefault();
          onSearchSubmit();
        }}
      >
        <div className="flex w-full items-center justify-between">
          <h2 className="text-lg font-semibold text-primary">{title}</h2>

          <ButtonGroup>
            <Input
              data-testid={searchId}
              placeholder={placeholder}
              value={search}
              onChange={(event) => onSearchChange(event.target.value)}
              maxLength={50}
              className="h-9 border-border bg-background px-3 shadow-none focus-visible:ring-0"
            />

            <Button
              data-testid={searchButtonId}
              type="submit" variant="outline" aria-label="Search">
              <Search />
            </Button>
          </ButtonGroup>
        </div>
      </form>
    </div>
  );
}
