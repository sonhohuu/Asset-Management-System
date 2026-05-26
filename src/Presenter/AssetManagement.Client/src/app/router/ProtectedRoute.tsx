import { Navigate, Outlet } from "react-router-dom";

import { fakeUser, hasRole } from "@/app/router/auth";
import type { UserRole } from "@/app/router/routes";

type ProtectedRouteProps = {
  allowedRoles?: UserRole[];
};

export function ProtectedRoute({
  allowedRoles,
}: Readonly<ProtectedRouteProps>) {
  if (!fakeUser.isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (!hasRole(fakeUser.role, allowedRoles)) {
    return <Navigate to="/" replace />;
  }

  return <Outlet />;
}
