import { Navigate, Outlet } from "react-router-dom";

// import { fakeUser, hasRole } from "@/app/router/auth";
import type { UserRole } from "@/app/router/routes";
import { useAuthContext } from "@/hooks/useAuthContext";

type ProtectedRouteProps = {
  allowedRoles?: UserRole[];
};

export function ProtectedRoute({
  allowedRoles,
}: Readonly<ProtectedRouteProps>) {
  const { isAuthenticated, user } = useAuthContext();

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && user && !allowedRoles.includes(user.role)) {
    return <Navigate to="/404" replace />;
  }

  return <Outlet />;
}
