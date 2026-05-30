import type { ReactNode } from "react";

import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { cn } from "@/lib/utils";

type AppCardProps = {
  title: string;
  children: ReactNode;
  className?: string;
  headerClassName?: string;
  contentClassName?: string;
};

export function AppCard({
  title,
  children,
  className,
  headerClassName,
  contentClassName,
}: Readonly<AppCardProps>) {
  return (
    <Card
      className={cn(
        "gap-0 overflow-hidden rounded-2xl border border-zinc-500 p-0 shadow-none",
        className,
      )}
    >
      <CardHeader
        className={cn(
          "flex items-center border-b border-zinc-500 bg-sidebar px-10 py-4",
          headerClassName,
        )}
      >
        <CardTitle className="text-lg font-bold text-primary [.border-b]:pb-0">
          {title}
        </CardTitle>
      </CardHeader>

      <CardContent className={cn("px-10 py-6 text-zinc-600", contentClassName)}>
        {children}
      </CardContent>
    </Card>
  );
}
