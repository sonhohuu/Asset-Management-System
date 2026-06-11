import React from "react";

import { AppDialog } from "@/shared/components/AppDialog";
import { Spinner } from "@/components/ui/spinner";

import { assignmentDetailFields } from "../constants/assignmentDetailFields";
import type { AssignmentDetail } from "../types/assignment.types";

type AssignmentDetailDialogProps = {
  assignment: AssignmentDetail | null;
  open: boolean;
  onClose: () => void;
  onCloseComplete?: () => void;
  isLoading?: boolean;
  error?: Error | null;
};

export function AssignmentDetailDialog({
  assignment,
  open,
  onClose,
  onCloseComplete,
  isLoading,
  error,
}: Readonly<AssignmentDetailDialogProps>) {
  return (
    <AppDialog
      open={open}
      onOpenChange={(isOpen) => !isOpen && onClose()}
      onOpenChangeComplete={(isOpen) => !isOpen && onCloseComplete?.()}
      title="Detailed Assignment Information"
      showCloseButton
      className="md:max-w-lg"
      testId="assignmentDetailModal"
      titleTestId="modalTitle"
      closeButtonTestId="closeButton"
    >
      {isLoading && (
        <div className="text-center">
          <Spinner className="mx-auto mb-4" />
          <p className="mt-2 text-sm text-gray-500">Loading details...</p>
        </div>
      )}

      {error && (
        <div className="text-center">
          <p className="font-medium text-red-500">Failed to load details.</p>
          <p className="mt-1 text-sm text-red-500">{error.message}</p>
        </div>
      )}

      {!isLoading && !error && assignment && (
        <div className="grid grid-cols-[140px_1fr] gap-y-4 text-zinc-500">
          {assignmentDetailFields.map((field) => {
            const raw = assignment[field.key];
            const display = field.render
              ? field.render(raw)
              : String(raw ?? "");
            return (
              <React.Fragment key={field.testId}>
                <span>{field.label}</span>
                <span data-testid={field.testId} className="wrap-break-word min-w-0">
                  {display}
                </span>
              </React.Fragment>
            );
          })}
        </div>
      )}
    </AppDialog>
  );
}
