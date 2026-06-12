import { Search } from "lucide-react";

import { Button } from "@/components/ui/button";
import { ButtonGroup } from "@/components/ui/button-group";
import { Input } from "@/components/ui/input";
import { cn } from "@/lib/utils";
import { DateFilter } from "@/shared/components/DateFilter";
import { MultiSelectFilter } from "@/shared/components/MultiSelectFilter";

import { RETURNING_REQUEST_STATE_OPTIONS } from "../constants/returningRequestStateLabels";

type ReturningRequestFiltersProps = {
  search: string;
  selectedStates: string[];
  returnedDate: Date | undefined;
  onSearchChange: (value: string) => void;
  onSearchSubmit: () => void;
  onStatesChange: (values: string[]) => void;
  onReturnedDateChange: (date: Date | undefined) => void;
  className?: string;
};

export function ReturningRequestFilters({
  search,
  selectedStates,
  returnedDate,
  onSearchChange,
  onSearchSubmit,
  onStatesChange,
  onReturnedDateChange,
  className,
}: Readonly<ReturningRequestFiltersProps>) {
  return (
    <div
      className={cn(
        "flex flex-col gap-3 sm:flex-row sm:flex-wrap sm:items-center sm:justify-between",
        className,
      )}
    >
      <div className="flex flex-col gap-2 sm:flex-row sm:items-center">
        <MultiSelectFilter
          label="State"
          options={[...RETURNING_REQUEST_STATE_OPTIONS]}
          selectedValues={selectedStates}
          onChange={onStatesChange}
          width={52}
          testId="filterBtn"
        />
        <DateFilter
          placeholder="Returned Date"
          value={returnedDate}
          onChange={onReturnedDateChange}
          triggerTestId="returnedDateFilterTrigger"
        />
      </div>

      <form
        className="w-full sm:w-auto"
        onSubmit={(event) => {
          event.preventDefault();
          onSearchSubmit();
        }}
      >
        <ButtonGroup className="w-full sm:w-auto">
          <Input
            data-testid="searchTextbox"
            placeholder="Search..."
            value={search}
            onChange={(event) => onSearchChange(event.target.value)}
            maxLength={50}
            className="h-9 w-full border-border bg-background px-3 shadow-none focus-visible:ring-0 sm:w-60"
          />
          <Button
            type="submit"
            variant="outline"
            aria-label="Search"
            data-testid="searchBtn"
          >
            <Search />
          </Button>
        </ButtonGroup>
      </form>
    </div>
  );
}
