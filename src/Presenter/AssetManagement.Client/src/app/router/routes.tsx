import type { ReactNode } from "react";

import { HomePage } from "@/pages/HomePage";
import { LoginPage } from "@/pages/LoginPage";
import { NotFoundPage } from "@/pages/NotFoundPage";
import { ComponentsDemoPage } from "@/pages/ComponentsDemoPage";

export type UserRole = "admin" | "staff";

export type AppRoute = {
  path: string;
  label: string;
  element: ReactNode;
  allowedRoles?: UserRole[];
  showInSidebar?: boolean;
};

function PlaceholderPage({ title }: Readonly<{ title: string }>) {
  return <h2 className="text-xl font-bold text-primary">{title}</h2>;
}

export const publicRoutes = {
  login: {
    path: "/login",
    label: "Login",
    element: <LoginPage />,
  },
  test: {
    path: "/test",
    label: "Test",
    element: <ComponentsDemoPage />,
  },
  notFound: {
    path: "*",
    label: "Not Found",
    element: <NotFoundPage />,
  },
};

export const appRoutes: AppRoute[] = [
  {
    path: "/",
    label: "Home",
    element: <HomePage />,
    allowedRoles: ["admin", "staff"],
    showInSidebar: true,
  },
  {
    path: "/users",
    label: "Manage User",
    element: <PlaceholderPage title="User List" />,
    allowedRoles: ["admin"],
    showInSidebar: true,
  },
  {
    path: "/assets",
    label: "Manage Asset",
    element: <PlaceholderPage title="Asset List" />,
    allowedRoles: ["admin"],
    showInSidebar: true,
  },
  {
    path: "/assignments",
    label: "Manage Assignment",
    element: <PlaceholderPage title="Assignment List" />,
    allowedRoles: ["admin"],
    showInSidebar: true,
  },
  {
    path: "/returning-requests",
    label: "Request for Returning",
    element: <PlaceholderPage title="Request List" />,
    allowedRoles: ["admin"],
    showInSidebar: true,
  },
  {
    path: "/reports",
    label: "Report",
    element: <PlaceholderPage title="Report" />,
    allowedRoles: ["admin"],
    showInSidebar: true,
  },
];
