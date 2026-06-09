import { AppPage } from "@/shared/components/AppPage";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Popover, PopoverTrigger } from "@/components/ui/popover";
import type { UserRow } from "@/features/users/types/user.types";
import { Search } from "lucide-react";
import { useState } from "react";

import { SelectUserModal } from "./components/selectUserModal";

export function ManageAssignmentPage() {
  const [isSelectUserOpen, setIsSelectUserOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState<UserRow | null>(null);

  return (
    <AppPage title="Manage Assignment" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">Manage Assignment</h1>
      <div>
        <Popover open={isSelectUserOpen} onOpenChange={setIsSelectUserOpen}>
          <div className="flex items-center gap-2">
            <Input value={selectedUser?.fullName ?? ""} readOnly placeholder="Select a user" />

            <PopoverTrigger
              render={
                <Button type="button" variant="outline" aria-label="Search">
                  <Search />
                </Button>
              }
            />
          </div>

          <SelectUserModal
            selectedUser={selectedUser}
            onSave={(user) => {
              setSelectedUser(user);
              setIsSelectUserOpen(false);
            }}
            onCancel={() => setIsSelectUserOpen(false)}
          />
        </Popover>
      </div>
    </AppPage>
  );
}
