import { Outlet } from "react-router-dom";

import logo from "@/assets/logo.svg";

export function PublicLayout() {
  return (
    <div className="min-h-screen max-w-screen bg-background">
      <header className="flex h-17 items-center bg-primary px-16 text-primary-foreground">
        <img
          src={logo}
          alt="Logo"
          className="size-14 aspect-square p-px bg-white"
        />
        <h1 className="ml-4 text-lg font-bold">Online Asset Management</h1>
      </header>

      <main className="min-h-[calc(100vh-68px)] flex items-center justify-center p-6">
        <Outlet />
      </main>
    </div>
  );
}
