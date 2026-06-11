import { format } from "date-fns";

import type { ColumnDefinition } from "@/shared/components/DataTable";
import type { MyAssignmentListItem } from "../types/myAssignment.types";
import { MyAssignmentActionCell } from "../components/MyAssignmentActionCell";

const STATE_DISPLAY: Record<number, string> = {
  0: "Waiting for Acceptance",
  1: "Accepted",
  2: "Declined",
  3: "Waiting for Returning",
  4: "Returned",
};

export function createMyAssignmentTableColumns(): ColumnDefinition<MyAssignmentListItem>[] {
  return [
    {
      key: "assetCode",
      header: "Asset Code",
      sortable: true,
      testId: "assetCode",
    },
    {
      key: "assetName",
      header: "Asset Name",
      sortable: true,
      testId: "assetName",
    },
    { key: "category", header: "Category", sortable: true, testId: "category" },
    {
      key: "assignedDate",
      header: "Assigned Date",
      sortable: true,
      testId: "assignedDate",
      render: (row) => format(new Date(row.assignedDate), "dd/MM/yyyy"),
    },
    {
      key: "state",
      header: "State",
      sortable: true,
      testId: "state",
      render: (row) => STATE_DISPLAY[row.state] ?? String(row.state),
    },
    {
      key: "actions",
      header: "",
      sortable: false,
      width: "0px",
      render: (row) => <MyAssignmentActionCell assignment={row} />,
    },
  ];
}
