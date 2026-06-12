import type { ReactNode } from "react";
import { XSquare } from "lucide-react";

import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogOverlay,
  DialogTitle,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import type { Dialog as DialogPrimitive } from "@base-ui/react";

type AppDialogProps = {
  title: string;
  showCloseButton?: boolean;
  preventEscapeClose?: boolean;
  children: ReactNode;
  className?: string;
  overlayClassName?: string;
  testId?: string;
  titleTestId?: string;
  closeButtonTestId?: string;
};

export function AppDialog({
  open,
  onOpenChange,
  title,
  showCloseButton,
  preventEscapeClose = false,
  children,
  className,
  overlayClassName = "bg-white/50",
  testId,
  titleTestId,
  closeButtonTestId,
  ...props
}: DialogPrimitive.Root.Props & AppDialogProps) {
  return (
    <Dialog
      open={open}
      onOpenChange={(open, event) => {
        if (preventEscapeClose && event.reason === "escape-key") {
          event.cancel();
          return;
        }
        onOpenChange?.(open, event);
      }}
      disablePointerDismissal
      {...props}
    >
      <DialogOverlay className={overlayClassName} />
      <DialogContent
        showCloseButton={false}
        data-testid={testId}
        className={cn(
          "gap-0 overflow-hidden rounded-2xl border border-zinc-500 p-0 shadow-none",
          className,
        )}
      >
        <div
          className={cn(
            "flex items-center border-b border-zinc-500 bg-sidebar px-10 py-4",
            showCloseButton ? "justify-between" : "",
          )}
        >
          <DialogTitle className="text-lg font-bold text-primary" data-testid={titleTestId}>
            {title}
          </DialogTitle>

          {showCloseButton && (
            <DialogClose
              data-slot="dialog-close"
              data-testid={closeButtonTestId}
              render={<Button size="icon" variant="ghost" />}
            >
              <XSquare className="size-6 stroke-3 text-primary" />
              <span className="sr-only">Close</span>
            </DialogClose>
          )}
        </div>

        <div className="px-10 py-6 text-zinc-600">{children}</div>
      </DialogContent>
    </Dialog>
  );
}
