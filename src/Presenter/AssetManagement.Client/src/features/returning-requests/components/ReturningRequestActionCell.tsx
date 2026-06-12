import { useState } from "react";
import { Check, X } from "lucide-react";

import { Button } from "@/components/ui/button";

import type { ReturningRequestListItem } from "../types/returningRequest.types";
import { CancelReturningRequestDialog } from "./CancelReturningRequestDialog";
import { CompleteReturningRequestDialog } from "./CompleteRequestModal";

type ReturningRequestActionCellProps = {
  request: ReturningRequestListItem;
};

export function ReturningRequestActionCell({ request }: Readonly<ReturningRequestActionCellProps>) {
  const [cancelDialogOpen, setCancelDialogOpen] = useState(false);
  const canAct = request.state === "WaitingForReturning";
  const [openCompleteDialog, setOpenCompleteDialog] = useState(false);

  return (
    <>
      <div
        className="flex items-center justify-end gap-1"
        onClick={(event) => event.stopPropagation()}>
        <Button
          type="button"
          variant="ghost"
          size="icon-xs"
          disabled={!canAct}
          onClick={() => {
            setOpenCompleteDialog(true);
          }}
          aria-label="Complete returning request">
          <Check className="size-5 stroke-[3] text-destructive" />
        </Button>
        <Button
          type="button"
          variant="ghost"
          size="icon-xs"
          disabled={!canAct}
          aria-label="Cancel returning request"
          onClick={() => setCancelDialogOpen(true)}
          data-testid="cancelBtn">
          <X className="size-5 stroke-[3] text-foreground" />
        </Button>

        
      </div>
      <CancelReturningRequestDialog
          returningRequestId={request.id}
          open={cancelDialogOpen}
          onOpenChange={setCancelDialogOpen}
          onSuccess={() => setCancelDialogOpen(false)}
        />
      <CompleteReturningRequestDialog
        requestId={request.id}
        open={openCompleteDialog}
        onOpenChange={setOpenCompleteDialog}
        onSuccess={() => {
          setOpenCompleteDialog(false);
        }}
      />
    </>
  );
}
