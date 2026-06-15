import { Search } from "lucide-react";
import { useNavigate } from "react-router-dom";

import { Button } from "@/components/ui/button";
import { ButtonGroup } from "@/components/ui/button-group";
import { Input } from "@/components/ui/input";
import { DateFilter } from "@/shared/components/DateFilter";
import { MultiSelectFilter } from "@/shared/components/MultiSelectFilter";
import { cn } from "@/lib/utils";

import { ASSIGNMENT_STATE_OPTIONS } from "../constants/assignmentStateLabels";

type AssignmentFiltersProps = {
  search: string;
  selectedStates: string[];
  assignedDate: Date | undefined;
  onSearchChange: (v: string) => void;
  onSearchSubmit: () => void;
  onStatesChange: (v: string[]) => void;
  onAssignedDateChange: (date: Date | undefined) => void;
  className?: string;
};

export function AssignmentFilters({
  search,
  selectedStates,
  assignedDate,
  onSearchChange,
  onSearchSubmit,
  onStatesChange,
  onAssignedDateChange,
  className,
}: Readonly<AssignmentFiltersProps>) {
  const navigate = useNavigate();

  return (
    <div
      className={cn(
        "flex flex-col gap-2 sm:flex-row sm:flex-wrap sm:items-center sm:justify-between",
        className,
      )}
    >
      <div className="flex items-center gap-2">
        <MultiSelectFilter
          label="State"
          options={[...ASSIGNMENT_STATE_OPTIONS]}
          selectedValues={selectedStates}
          onChange={onStatesChange}
          width={52}
          testId="stateDropdown"
        />
        <DateFilter
          placeholder="Assigned Date"
          value={assignedDate}
          onChange={onAssignedDateChange}
          data-testid="assignedDateTxb"
          triggerTestId="assignedDatebtn"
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
              data-testid="searchTextbox"
              placeholder="Search..."
              value={search}
              onChange={(e) => onSearchChange(e.target.value)}
              maxLength={50}
              className="h-9 w-full border-border bg-background px-3 shadow-none focus-visible:ring-0 sm:w-auto"
            />
            <Button data-testid="searchIcon" type="submit" variant="outline" aria-label="Search">
              <Search />
            </Button>
          </ButtonGroup>
        </form>

        <Button
          data-testid="createBtn"
          type="button"
          className="w-full sm:w-auto"
          onClick={() => navigate("/assignments/create")}
        >
          Create new assignment
        </Button>
      </div>
    </div>
  );
}
