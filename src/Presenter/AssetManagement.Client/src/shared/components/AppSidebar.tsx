import { NavLink } from "react-router-dom";

import type { AppRoute } from "@/app/router/routes";
import logo from "@/assets/logo.svg";
import { cn } from "@/lib/utils";

type AppSidebarProps = {
  routes: AppRoute[];
  className?: string;
};

export function AppSidebar({ routes, className }: Readonly<AppSidebarProps>) {
  return (
    <aside className={cn("", className)}>
      <div className="mb-8">
        <img src={logo} alt="Logo" className="mb-4 h-20 aspect-square" />

        <p className="text-lg font-bold text-primary">
          Online Asset Management
        </p>
      </div>

      <nav className="w-64">
        {routes.map((route) => (
          <NavLink
            key={route.path}
            to={route.path}
            end={route.path === "/"}
            className={({ isActive }) =>
              cn(
                "block border-b border-background px-5 py-4 text-lg font-bold",
                "bg-sidebar text-foreground",
                isActive && "bg-primary text-primary-foreground",
              )
            }
          >
            {route.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
}
