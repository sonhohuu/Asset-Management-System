import { ChevronDown, KeyRound, LogOut } from "lucide-react";
import { useState } from "react";

import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

import { ChangePasswordDialog } from "@/features/auth/ChangePasswordDialog";

type AppHeaderProps = {
  title: string;
  username: string;
};

export function AppHeader({ title, username }: Readonly<AppHeaderProps>) {
  const [changePasswordOpen, setChangePasswordOpen] = useState(false);

  return (
    <header className="flex h-17 items-center justify-between bg-primary px-9 text-primary-foreground">
      <h1 className="text-lg font-bold">{title}</h1>

      <DropdownMenu>
        <DropdownMenuTrigger className="flex items-center gap-1 text-lg font-bold outline-none cursor-pointer">
          {username}
          <ChevronDown className="size-4" />
        </DropdownMenuTrigger>

        <DropdownMenuContent align="end" className="w-42">
          <DropdownMenuItem onClick={() => setChangePasswordOpen(true)}>
            <KeyRound className="size-4" />
            Change password
          </DropdownMenuItem>
          <DropdownMenuSeparator />
          <DropdownMenuItem variant="destructive">
            <LogOut className="size-4" />
            Log out
          </DropdownMenuItem>
        </DropdownMenuContent>
      </DropdownMenu>

      <ChangePasswordDialog
        open={changePasswordOpen}
        onOpenChange={setChangePasswordOpen}
      />
    </header>
  );
}
