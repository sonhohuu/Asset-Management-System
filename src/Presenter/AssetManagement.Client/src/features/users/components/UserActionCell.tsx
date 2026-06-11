import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Pencil, XCircle } from "lucide-react";

import { Button } from "@/components/ui/button";

import { DisableUserDialog } from "./DisableUserDialog";
import type { UserQueryState, UserRow } from "../types/user.types";

interface UserActionCellProps {
  user: UserRow;
  returnState?: UserQueryState;
}

export function UserActionCell({ user, returnState }: UserActionCellProps) {
  const navigate = useNavigate();
  const [disableDialogOpen, setDisableDialogOpen] = useState(false);

  return (
    <>
      <div className="flex items-center justify-end gap-2">
        <Button
          variant="ghost"
          size="icon-xs"
          data-testid="manage-user__table__edit-button"
          onClick={(event) => {
            event.stopPropagation();
            navigate(`/users/${user.id}/edit`, { state: { returnState } });
          }}
        >
          <Pencil className="size-4 fill-muted-foreground" />
        </Button>

        <Button
          variant="ghost"
          size="icon-xs"
          data-testid="manage-user__table__disable-button"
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
