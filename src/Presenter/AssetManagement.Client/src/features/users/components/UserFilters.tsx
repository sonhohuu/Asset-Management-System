import { Search } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { MultiSelectFilter } from "@/shared/components/MultiSelectFilter";
import type { UserRole } from "../types/user.types";
import { ButtonGroup } from "@/components/ui/button-group";
import { cn } from "@/lib/utils";

type UserFiltersProps = {
  search: string;
  roles: UserRole[];
  onSearchChange: (value: string) => void;
  onRolesChange: (roles: UserRole[]) => void;
  className?: string;
};

const roleOptions: UserRole[] = ["Admin", "Staff"];

export function UserFilters({
  search,
  roles,
  onSearchChange,
  onRolesChange: onRoleChange,
  className,
}: Readonly<UserFiltersProps>) {
  return (
    <div
      className={cn("flex flex-wrap items-center justify-between", className)}
    >
      <MultiSelectFilter
        label="Type"
        options={roleOptions}
        selectedValues={roles}
        onChange={(values) => {
          onRoleChange(values as UserRole[]);
        }}
        width={36}
      />

      <div className="flex items-center gap-12">
        <ButtonGroup>
          <Input
            placeholder="Search..."
            value={search}
            onChange={(event) => onSearchChange(event.target.value)}
            className="h-9 border-border bg-background px-3 shadow-none focus-visible:ring-0"
          />
          <Button variant="outline" aria-label="Search">
            <Search />
          </Button>
        </ButtonGroup>

        <Button>Create new user</Button>
      </div>
    </div>
  );
}
