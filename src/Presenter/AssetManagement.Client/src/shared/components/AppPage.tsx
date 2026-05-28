import type { PropsWithChildren } from "react";

import { cn } from "@/lib/utils";

const APP_NAME = "Online Asset Management | NashTech";

type AppPageProps = PropsWithChildren<{
  title?: string;
  className?: string;
}>;

export function AppPage({
  title,
  className,
  children,
}: Readonly<AppPageProps>) {
  return (
    <>
      <title>{title ? `${title} | ${APP_NAME}` : APP_NAME}</title>

      <div className={cn("min-w-0", className)}>{children}</div>
    </>
  );
}
