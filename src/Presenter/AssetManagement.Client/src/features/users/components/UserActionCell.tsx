import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Pencil, XCircle } from "lucide-react";

import { Button } from "@/components/ui/button";

import { DisableUserDialog } from "../DisableUserDialog";
import type { UserRow } from "../types/user.types";

export function UserActionCell({ user }: { user: UserRow }) {
  const navigate = useNavigate();
  const [disableDialogOpen, setDisableDialogOpen] = useState(false);

  return (
    <>
      <div className="flex items-center justify-end gap-2">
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

        <Button
          variant="ghost"
          size="icon-xs"
          disabled={user.hasValidAssignments}
          onClick={(event) => {
            event.stopPropagation();
            setDisableDialogOpen(true);
          }}
        >
          <XCircle className="size-4 text-destructive" />
        </Button>
      </div>

      <DisableUserDialog
        userId={user.id}
        open={disableDialogOpen}
        onOpenChange={setDisableDialogOpen}
        onSuccess={() => {
          setDisableDialogOpen(false);
        }}
      />
    </>
  );
}
