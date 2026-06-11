import React from "react";
import { cn } from "@/lib/utils";

import { AppDialog } from "./AppDialog";
import { Spinner } from "@/components/ui/spinner";

export type DetailField<T> = {
  label: string;
  key: keyof T;
  render?: (value: T[keyof T], data: T) => React.ReactNode;
};

type DetailDialogProps<T> = {
  title: string;
  open: boolean;
  data: T | null;
  isLoading?: boolean;
  error?: Error | null;
  fields: DetailField<T>[];
  onClose: () => void;
  onCloseComplete?: () => void;
  className?: string; 
  contentClassName?: string;
};

export function DetailDialog<T>({
  title,
  open,
  data,
  isLoading,
  error,
  fields,
  onClose,
  onCloseComplete,
  className,
  contentClassName = "w-4/5",
}: Readonly<DetailDialogProps<T>>) {
  return (
    <AppDialog
      open={open}
      onOpenChange={(open) => !open && onClose()}
      onOpenChangeComplete={(open) => !open && onCloseComplete?.()}
      title={title}
      showCloseButton
      className={className ?? "md:max-w-lg"}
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

      {!isLoading && !error && data && (
        <div className={cn("grid grid-cols-[140px_1fr] gap-y-4 text-zinc-500", contentClassName)}>
          {fields.map((field) => (
            <React.Fragment key={String(field.key)}>
              <span data-testid={`detail-label-${String(field.key)}`}>
                {field.label}
              </span>

              <span
                data-testid={`detail-value-${String(field.key)}`}
                className="wrap-break-word min-w-0"
              >
                {field.render
                  ? field.render(data[field.key], data)
                  : String(data[field.key] ?? "")}
              </span>
            </React.Fragment>
          ))}
        </div>
      )}
    </AppDialog>
  );
}
