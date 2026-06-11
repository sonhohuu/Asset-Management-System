import { useState } from "react";
import { Check, X, RotateCcw } from "lucide-react";

import { Button } from "@/components/ui/button";
import type { MyAssignmentListItem } from "../types/myAssignment.types";
import { RespondAssignmentDialog } from "./RespondAssignmentDialog";

type Props = { assignment: MyAssignmentListItem };

type DialogState = { open: boolean; action: "Accept" | "Decline" };

export function MyAssignmentActionCell({ assignment }: Readonly<Props>) {
  const [dialog, setDialog] = useState<DialogState>({ open: false, action: "Accept" });

  const isWFA = assignment.state === 0;
  const isAccepted = assignment.state === 1;

  function openDialog(action: "Accept" | "Decline") {
    setDialog({ open: true, action });
  }

  return (
    <div
      className="flex items-center justify-end gap-2"
      onClick={(e) => e.stopPropagation()}
      style={{ cursor: "default" }}
    >
      <span className={!isWFA ? "cursor-default" : undefined}>
        <Button
          size="icon-xs"
          variant="ghost"
          disabled={!isWFA}
          data-testid="acceptBtn"
          className="text-green-600"
          onClick={() => openDialog("Accept")}
        >
          <Check className="size-4" />
        </Button>
      </span>

      <span className={!isWFA ? "cursor-default" : undefined}>
        <Button
          size="icon-xs"
          variant="ghost"
          disabled={!isWFA}
          data-testid="declineBtn"
          className="text-destructive"
          onClick={() => openDialog("Decline")}
        >
          <X className="size-4" />
        </Button>
      </span>

      <span className={!isAccepted ? "cursor-default" : undefined}>
        <Button
          size="icon-xs"
          variant="ghost"
          disabled={!isAccepted}
          className="text-blue-500"
          onClick={() => { /* stub — return flow */ }}
        >
          <RotateCcw className="size-4" />
        </Button>
      </span>

      <RespondAssignmentDialog
        assignmentId={assignment.id}
        action={dialog.action}
        open={dialog.open}
        onOpenChange={(open) => setDialog((s) => ({ ...s, open }))}
        onSuccess={() => setDialog((s) => ({ ...s, open: false }))}
      />
    </div>
  );
}
