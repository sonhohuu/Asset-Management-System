import { Pencil, XCircle } from "lucide-react";
import { toast } from "sonner";

import type { UserRow } from "../types/user.types";

import { Button } from "@/components/ui/button";
import type { ColumnDefinition } from "@/shared/components/DataTable";

export const userTableColumns: ColumnDefinition<UserRow>[] = [
  {
    key: "staffCode",
    header: "Staff Code",
    sortable: true,
  },
  {
    key: "fullName",
    header: "Full Name",
    sortable: true,
  },
  {
    key: "username",
    header: "Username",
  },
  {
    key: "joinedDate",
    header: "Joined Date",
    sortable: true,
  },
  {
    key: "type",
    header: "Type",
    sortable: true,
  },
  {
    key: "actions",
    header: "",
    width: "0px", // make column width fit content
    className: "justify-end",
    render: (user) => (
      <div className="flex items-center gap-2">
        <Button
          variant="ghost"
          size="icon-xs"
          onClick={(event) => {
            event.stopPropagation();

            // TODO: navigate to edit page
            toast.success("Edit user", {
              description: `${user.fullName} (${user.username})`,
            });
          }}
        >
          <Pencil className="size-4 fill-muted-foreground" />
        </Button>

        <Button
          variant="ghost"
          size="icon-xs"
          disabled={user.hasValidAssignments}
          onClick={(event) => {
            event.stopPropagation();

            // TODO: call API to disable user
            toast.error("Disable user", {
              description: user.hasValidAssignments
                ? "Cannot disable user with valid assignments."
                : `${user.fullName} (${user.username})`,
            });
          }}
        >
          <XCircle className="size-4 text-destructive" />
        </Button>
      </div>
    ),
  },
];
