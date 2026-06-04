import { useNavigate } from "react-router-dom";
import { Search } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { MultiSelectFilter } from "@/shared/components/MultiSelectFilter";
import { ButtonGroup } from "@/components/ui/button-group";
import { cn } from "@/lib/utils";

import type { UserRole } from "../types/user.types";

type UserFiltersProps = {
  search: string;
  roles: UserRole[];
  onSearchChange: (value: string) => void;
  onSearchSubmit: () => void;
  onRolesChange: (roles: UserRole[]) => void;
  className?: string;
};

const roleOptions: UserRole[] = ["Admin", "Staff"];

export function UserFilters({
  search,
  roles,
  onSearchChange,
  onSearchSubmit,
  onRolesChange,
  className,
}: Readonly<UserFiltersProps>) {
  const navigate = useNavigate();

  return (
    <div
      className={cn("flex flex-wrap items-center justify-between", className)}
    >
      <MultiSelectFilter
        label="Type"
        options={roleOptions}
        selectedValues={roles}
        onChange={(values) => {
          onRolesChange(values as UserRole[]);
        }}
        width={36}
      />

      <div className="flex items-center gap-12">
        <form
          onSubmit={(event) => {
            event.preventDefault();
            onSearchSubmit();
          }}
        >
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
        </form>

        <Button type="button" onClick={() => navigate("/users/create")}>
          Create new user
        </Button>
      </div>
    </div>
  );
}
