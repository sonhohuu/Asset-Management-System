import type { UserRow } from "../../users/types/user.types";
import type { ColumnDefinition } from "@/shared/components/DataTable";
import { RadioGroupItem } from "@/components/ui/radio-group";


type SelectUserTableColumnsArgs = {
  selectedUserId: string | null;
  onSelectUser: (user: UserRow | null) => void;
};

export function selectUserTableColumns({
  selected,
  onSelectUser,
}: SelectUserTableColumnsArgs): ColumnDefinition<UserRow>[] {
  return [
    {
      key: "select",
      showHeaderBorder: false,
      header: "",
      width: "0px",
      className: "border-b-0",
      render:
        // <div onClick={(event) => event.stopPropagation()}>
        //   <Checkbox
        //     checked={selectedUserId === user.id}
        //     onCheckedChange={(checked) => {
        //       onSelectUser(checked ? user : null);
        //     }}
        //   />
        // </div>
        (user: UserRow) => (
          <RadioGroupItem
              value={user.id}
              className="h-4 w-4 rounded-full"
          />
        ),
    },
    {
      key: "staffCode",
      header: "Staff Code",
      sortable: true,
    },
    {
      key: "fullName",
      header: "Full Name",
      sortable: true,
    },
    {
      key: "type",
      header: "Type",
      showHeaderBorder: true,
      headerClassName: "border-b-2 border-zinc-600",
      className: "border-b border-zinc-300",
      sortable: true,
    },
  ];
}
