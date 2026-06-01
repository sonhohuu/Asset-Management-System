import { useEffect, useState } from "react";
import { useLocation, Outlet } from "react-router-dom";

import { hasRole } from "@/app/router/auth";
import { appRoutes } from "@/app/router/routes";
import { ChangePasswordFirstTimeDialog } from "@/features/auth/ChangePasswordFirstTimeDialog";
import { useAuthContext } from "@/hooks/useAuthContext";
import { cn } from "@/lib/utils";
import { AppHeader } from "@/shared/components/AppHeader";
import { AppSidebar } from "@/shared/components/AppSidebar";
import { Drawer, DrawerContent } from "@/components/ui/drawer";

export function AppLayout() {
  const location = useLocation();
  const { user } = useAuthContext();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [changePasswordFirstTimeOpen, setChangePasswordTimeOpen] = useState(
    !user?.hasChangedPasswordFirstTime,
  );

  const currentRoute = appRoutes.find(
    (route) => route.path === location.pathname,
  );

  const visibleRoutes = appRoutes.filter(
    (route) => route.showInSidebar && hasRole(user!.role, route.allowedRoles),
  );

  return (
    <div className="min-h-screen max-w-screen overflow-x-hidden bg-background">
      <AppHeader
        title={currentRoute?.label ?? "Online Asset Management"}
        username={user!.username}
        onMenuClick={() => setSidebarOpen(true)}
      />

      <div className="flex gap-12 px-4 pt-6 md:px-9 md:pt-12">
        <AppSidebar
          routes={visibleRoutes}
          className="hidden shrink-0 md:block"
        />

        <main className="min-w-0 flex-1">
          <Outlet />
        </main>
      </div>

      <Drawer direction="left" open={sidebarOpen} onOpenChange={setSidebarOpen}>
        <DrawerContent className="h-full rounded-none border-r border-border bg-background p-6">
          <AppSidebar
            routes={visibleRoutes}
            onNavigate={() => setSidebarOpen(false)}
          />
        </DrawerContent>
      </Drawer>

      <ChangePasswordFirstTimeDialog
        open={changePasswordFirstTimeOpen}
        onOpenChange={setChangePasswordTimeOpen}
      />
    </div>
  );
}
