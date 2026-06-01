import { Navigate, Outlet } from "react-router-dom";

// import { fakeUser, hasRole } from "@/app/router/auth";
import type { UserRole } from "@/app/router/routes";
import { useAuthContext } from "@/hooks/useAuthContext";
import { useEffect, useState } from "react";

type ProtectedRouteProps = {
  allowedRoles?: UserRole[];
};

export function ProtectedRoute({
  allowedRoles,
}: Readonly<ProtectedRouteProps>) {
  const { isAuthenticated, user } = useAuthContext();
  const [isChecking, setIsChecking] = useState(true);
  const [authenticated, setAuthenticated] = useState(false);

  useEffect(() => {
    async function checkAuth() {
      try {
        const result = await isAuthenticated();
        setAuthenticated(result);
      } finally {
        setIsChecking(false);
      }
    }
    checkAuth();
  }, [isAuthenticated]);

  useEffect(() => {
    if (!isChecking) {
      setAuthenticated(Boolean(user));
    }
  }, [user, isChecking]);

  if (isChecking) {
    return <div>Loading...</div>;
  }

  if (!authenticated) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && user && !allowedRoles.includes(user.role)) {
    return <Navigate to="/404" replace />;
  }

  return <Outlet />;
}
