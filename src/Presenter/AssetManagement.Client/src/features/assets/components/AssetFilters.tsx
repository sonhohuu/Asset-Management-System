import { useNavigate } from "react-router-dom";
import { Search } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { ButtonGroup } from "@/components/ui/button-group";
import { MultiSelectFilter } from "@/shared/components/MultiSelectFilter";
import { cn } from "@/lib/utils";

const STATE_OPTIONS = [
  "Assigned",
  "Available",
  "Not Available",
  "Waiting for Recycling",
  "Recycled",
];

export const STATE_LABEL_TO_API: Record<string, string> = {
  Assigned:                "Assigned",
  Available:               "Available",
  "Not Available":         "NotAvailable",
  "Waiting for Recycling": "WaitingForRecycling",
  Recycled:                "Recycled",
};

export const DEFAULT_STATES = ["Assigned", "Available", "Not Available"];

type AssetFiltersProps = {
  search: string;
  selectedStates: string[];
  selectedCategories: string[];
  categoryOptions: string[];
  onSearchChange: (v: string) => void;
  onSearchSubmit: () => void;
  onStatesChange: (v: string[]) => void;
  onCategoriesChange: (v: string[]) => void;
  className?: string;
};

export function AssetFilters({
  search,
  selectedStates,
  selectedCategories,
  categoryOptions,
  onSearchChange,
  onSearchSubmit,
  onStatesChange,
  onCategoriesChange,
  className,
}: Readonly<AssetFiltersProps>) {
  const navigate = useNavigate();

  return (
    <div className={cn("flex flex-col gap-2 sm:flex-row sm:flex-wrap sm:items-center sm:justify-between", className)}>
      <div className="flex items-center gap-2">
        <MultiSelectFilter
          label="State"
          options={STATE_OPTIONS}
          selectedValues={selectedStates}
          onChange={onStatesChange}
          width={36}
        />
        <MultiSelectFilter
          label="Category"
          options={categoryOptions}
          selectedValues={selectedCategories}
          onChange={onCategoriesChange}
          width={36}
        />
      </div>

      <div className="flex flex-col gap-2 sm:flex-row sm:items-center sm:gap-12">
        <form
          className="w-full sm:w-auto"
          onSubmit={(e) => {
            e.preventDefault();
            onSearchSubmit();
          }}
        >
          <ButtonGroup className="w-full sm:w-auto">
            <Input
              placeholder="Search..."
              value={search}
              onChange={(e) => onSearchChange(e.target.value)}
              maxLength={50}
              className="h-9 w-full border-border bg-background px-3 shadow-none focus-visible:ring-0 sm:w-auto"
            />
            <Button type="submit" variant="outline" aria-label="Search">
              <Search />
            </Button>
          </ButtonGroup>
        </form>

        <Button
          type="button"
          className="w-full sm:w-auto"
          onClick={() => navigate("/assets/create")}
        >
          Create new asset
        </Button>
      </div>
    </div>
  );
}
