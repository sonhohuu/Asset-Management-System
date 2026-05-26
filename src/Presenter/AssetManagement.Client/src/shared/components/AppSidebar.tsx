import type { AppRoute } from "@/app/router/routes";

type AppSidebarProps = {
  routes: AppRoute[];
};

export function AppSidebar({}: Readonly<AppSidebarProps>) {
  return <aside className="w-80 shrink-0 px-9 pt-12"></aside>;
}
