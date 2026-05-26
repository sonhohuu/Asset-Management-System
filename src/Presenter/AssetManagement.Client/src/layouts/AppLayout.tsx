import { useLocation, Outlet } from "react-router-dom";

import { fakeUser, hasRole } from "@/app/router/auth";
import { appRoutes } from "@/app/router/routes";
import { AppHeader } from "@/shared/components/AppHeader";
import { AppSidebar } from "@/shared/components/AppSidebar";

export function AppLayout() {
  const location = useLocation();

  const currentRoute = appRoutes.find(
    (route) => route.path === location.pathname,
  );

  const visibleRoutes = appRoutes.filter(
    (route) =>
      route.showInSidebar && hasRole(fakeUser.role, route.allowedRoles),
  );

  return (
    <div className="min-h-screen bg-background">
      <AppHeader
        title={currentRoute?.label ?? "Online Asset Management"}
        username={fakeUser.username}
      />

      <div className="flex">
        <AppSidebar routes={visibleRoutes} />

        <main className="flex-1 px-20 py-24">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
