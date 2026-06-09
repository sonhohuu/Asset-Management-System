import { Search } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { ButtonGroup } from "@/components/ui/button-group";
import { cn } from "@/lib/utils";

type UserFiltersProps = {
  title: string;
  search: string;
  onSearchChange: (value: string) => void;
  onSearchSubmit: () => void;
  className?: string;
};

export function SelectUserFilters({
  title,
  search,
  onSearchChange,
  onSearchSubmit,
  className,
}: Readonly<UserFiltersProps>) {
  return (
    <div className={cn("flex items-center justify-between w-full", className)}>
        <form className="w-full"
          onSubmit={(event) => {
            event.preventDefault();
            onSearchSubmit();
          }}>
          <div className="flex items-center justify-between w-full">
            <h2 className="text-lg font-semibold text-primary">{title}</h2>
            <ButtonGroup>
              <Input
                placeholder="Search..."
                value={search}
                onChange={(event) => onSearchChange(event.target.value)}
                maxLength={50}
                className="h-9 border-border bg-background px-3 shadow-none focus-visible:ring-0"
              />

              <Button type="submit" variant="outline" aria-label="Search">
                <Search />
              </Button>
            </ButtonGroup>
          </div>
        </form>

    </div>
  );
}
