import { ChevronDown, KeyRound, LogOut, Menu } from "lucide-react";
import { useState } from "react";

import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

import { ChangePasswordDialog } from "@/features/auth/ChangePasswordDialog";
import { authApi } from "@/features/auth/api/auth.api";
import { useAuthContext } from "@/hooks/useAuthContext";
// import axios from "axios";
// import { ApiError } from "../types/api.types";
import { useNavigate } from "react-router-dom";
import { Button } from "@/components/ui/button";

type AppHeaderProps = {
  title: string;
  username: string;
  onMenuClick: () => void;
};

export function AppHeader({
  title,
  username,
  onMenuClick,
}: Readonly<AppHeaderProps>) {
  const [changePasswordOpen, setChangePasswordOpen] = useState(false);
  const { logout } = useAuthContext();
  const navigate = useNavigate();

  async function logoutHandle() {
    try {
      await authApi.logout();
    } catch (error) {
      console.log(error);
    } finally {
      logout();
      navigate("/login");
    }
  }

  return (
    // <header className="flex h-17 items-center justify-between bg-primary px-9 text-primary-foreground">
    //   <h1 className="text-lg font-bold">{title}</h1>

    //   <DropdownMenu>
    //     <DropdownMenuTrigger className="flex items-center gap-1 text-lg font-bold outline-none cursor-pointer">
    //       {username}
    //       <ChevronDown className="size-4" />
    //     </DropdownMenuTrigger>

    //     <DropdownMenuContent align="end" className="w-42">
    //       <DropdownMenuItem onClick={() => setChangePasswordOpen(true)}>
    //         <KeyRound className="size-4" />
    //         Change password
    //       </DropdownMenuItem>
    //       <DropdownMenuSeparator />
    //       <DropdownMenuItem variant="destructive">
    //         <LogOut className="size-4" />
    //         Log out
    //       </DropdownMenuItem>
    //     </DropdownMenuContent>
    //   </DropdownMenu>

    //   <ChangePasswordDialog
    //     open={changePasswordOpen}
    //     onOpenChange={setChangePasswordOpen}
    //   />
    // </header>
    <header className="flex h-17 items-center justify-between bg-primary px-4 text-primary-foreground md:px-9">
      <div className="flex min-w-0 items-center gap-3">
        <Button
          type="button"
          variant="ghost"
          size="icon-sm"
          className="text-primary-foreground hover:bg-primary/80 md:hidden"
          onClick={onMenuClick}
        >
          <Menu className="size-5" />
        </Button>

        <h1 className="truncate text-lg font-bold">{title}</h1>
      </div>

      <DropdownMenu>
        <DropdownMenuTrigger className="flex shrink-0 cursor-pointer items-center gap-1 text-lg font-bold outline-none">
          {username}
          <ChevronDown className="size-4" />
        </DropdownMenuTrigger>

        <DropdownMenuContent align="end" className="w-42">
          <DropdownMenuItem onClick={() => setChangePasswordOpen(true)}>
            <KeyRound className="size-4" />
            Change password
          </DropdownMenuItem>

          <DropdownMenuSeparator />
          <DropdownMenuItem
            onClick={() => logoutHandle()}
            variant="destructive"
          >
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
