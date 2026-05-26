import type { PropsWithChildren } from "react";

const APP_NAME = "Online Asset Management | NashTech";

type AppPageProps = PropsWithChildren<{
  title?: string;
}>;

export function AppPage({ title, children }: Readonly<AppPageProps>) {
  return (
    <>
      <title>{title ? `${title} | ${APP_NAME}` : APP_NAME}</title>

      {children}
    </>
  );
}
