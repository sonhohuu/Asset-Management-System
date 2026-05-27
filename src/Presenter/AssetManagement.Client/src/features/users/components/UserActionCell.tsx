import { useNavigate } from "react-router-dom";

import type { UserRow } from "../types/user.types";
import { Button } from "@/components/ui/button";
import { Pencil } from "lucide-react";
import { DisableUserDialog } from "../DisableUserDialog";

export function UserActionCell({ user }: { user: UserRow }) {
  const navigate = useNavigate();

  return (
    <div className="flex items-center gap-2">
      <Button
        variant="ghost"
        size="icon-xs"
        onClick={(event) => {
          event.stopPropagation();
          navigate(`/users/${user.id}/edit`);
        }}
      >
        <Pencil className="size-4 fill-muted-foreground" />
      </Button>

      <DisableUserDialog
        userId={user.id}
        disabled={user.hasValidAssignments}
        onSuccess={() => {}}
      />
    </div>
  );
}