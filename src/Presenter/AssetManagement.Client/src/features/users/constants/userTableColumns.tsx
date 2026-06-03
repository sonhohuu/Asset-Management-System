import { format } from "date-fns";

import type { UserQueryState, UserRow } from "../types/user.types";
import { UserActionCell } from "../components/UserActionCell";

import type { ColumnDefinition } from "@/shared/components/DataTable";

export function createUserTableColumns(
  returnState?: UserQueryState,
): ColumnDefinition<UserRow>[] {
  return [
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
      key: "username",
      header: "Username",
    },
    {
      key: "joinedDate",
      header: "Joined Date",
      sortable: true,
      render: (user) => format(new Date(user.joinedDate), "dd/MM/yyyy"),
    },
    {
      key: "type",
      header: "Type",
      sortable: true,
    },
    {
      key: "actions",
      header: "",
      width: "0px",
      className: "justify-end",
      render: (user) => (
        <UserActionCell user={user} returnState={returnState} />
      ),
    },
  ];
}
