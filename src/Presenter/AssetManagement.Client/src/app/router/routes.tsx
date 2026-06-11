import type { ReactNode } from "react";

import { HomePage } from "@/features/home/HomePage";
import { LoginPage } from "@/features/auth/LoginPage";
import { ManageUserPage } from "@/features/users/ManageUserPage";
import { ManageAssetPage } from "@/features/assets/ManageAssetPage";
import { ManageAssignmentPage } from "@/features/assignments/ManageAssignmentPage";
import { RequestForReturningPage } from "@/features/returning-requests/RequestForReturningPage";
// TODO: Uncomment when ReportPage is ready
// import { ReportPage } from "@/features/report/ReportPage";
import { NotFoundPage } from "@/pages/NotFoundPage";
import { ComponentsDemoPage } from "@/pages/ComponentsDemoPage";
import { CreateUserPage } from "@/features/users/CreateUserPage";
import { EditUserPage } from "@/features/users/EditUserPage";
import { EditAssetPage } from "@/features/assets/EditAssetPage";
import { CreateAssetPage } from "@/features/assets/CreateAssetPage";
import { CreateAssignmentPage } from "@/features/assignments/CreateAssignmentPage";
import { EditAssignmentPage } from "@/features/assignments/EditAssignmentPage";

export type UserRole = "Admin" | "Staff";

export type AppRoute = {
  path: string;
  label: string;
  title: string;
  element: ReactNode;
  allowedRoles?: UserRole[];
  showInSidebar?: boolean;
};

export type PublicRoute = {
  path: string;
  label: string;
  title: string;
  element: ReactNode;
};

export const publicRoutes = {
  login: {
    path: "/login",
    label: "Login",
    title: "Login",
    element: <LoginPage />,
  },

  test: {
    path: "/test",
    label: "Components Demo",
    title: "Components Demo",
    element: <ComponentsDemoPage />,
  },

  notFound: {
    path: "*",
    label: "Not Found",
    title: "Not Found",
    element: <NotFoundPage />,
  },
} satisfies Record<string, PublicRoute>;

export const appRoutes: AppRoute[] = [
  {
    path: "/",
    label: "Home",
    title: "Home",
    element: <HomePage />,
    allowedRoles: ["Admin", "Staff"],
    showInSidebar: true,
  },

  {
    path: "/users",
    label: "Manage User",
    title: "Manage User",
    element: <ManageUserPage />,
    allowedRoles: ["Admin"],
    showInSidebar: true,
  },

  {
    path: "/users/create",
    label: "Create User",
    title: "Create User",
    element: <CreateUserPage />,
    allowedRoles: ["Admin"],
    showInSidebar: false,
  },

  {
    path: "/users/:id/edit",
    label: "Edit User",
    title: "Edit User",
    element: <EditUserPage />,
    allowedRoles: ["Admin"],
    showInSidebar: false,
  },

  {
    path: "/assets",
    label: "Manage Asset",
    title: "Manage Asset",
    element: <ManageAssetPage />,
    allowedRoles: ["Admin"],
    showInSidebar: true,
  },

  {
    path: "/assets/create",
    label: "Create Asset",
    title: "Create Asset",
    element: <CreateAssetPage />,
    allowedRoles: ["Admin"],
    showInSidebar: false,
  },

  {
    path: "/assets/:id/edit",
    label: "Edit Asset",
    title: "Edit Asset",
    element: <EditAssetPage />,
    allowedRoles: ["Admin"],
    showInSidebar: false,
  },

  {
    path: "/assignments",
    label: "Manage Assignment",
    title: "Manage Assignment",
    element: <ManageAssignmentPage />,
    allowedRoles: ["Admin"],
    showInSidebar: true,
  },

  {
    path: "/assignments/create",
    label: "Create New Assignment",
    title: "Create Assignment",
    element: <CreateAssignmentPage />,
    allowedRoles: ["Admin"],
  },

  {
    path: "/assignments/:id/edit",
    label: "Edit Assignment",
    title: "Edit Assignment",
    element: <EditAssignmentPage />,
    allowedRoles: ["Admin"],
  },

  {
    path: "/returning-requests",
    label: "Request for Returning",
    title: "Request for Returning",
    element: <RequestForReturningPage />,
    allowedRoles: ["Admin"],
    showInSidebar: true,
  },

  // TODO: Uncomment when ReportPage is ready
  // {
  //   path: "/reports",
  //   label: "Report",
  //   title: "Report",
  //   element: <ReportPage />,
  //   allowedRoles: ["Admin"],
  //   showInSidebar: true,
  // },
];
