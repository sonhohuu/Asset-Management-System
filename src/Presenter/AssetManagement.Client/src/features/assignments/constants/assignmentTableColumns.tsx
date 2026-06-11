import { format } from "date-fns";

import type { ColumnDefinition } from "@/shared/components/DataTable";

import { AssignmentActionCell } from "../components/AssignmentActionCell";
import { formatAssignmentState } from "./assignmentStateLabels";
import type { AssignmentListItem } from "../types/assignment.types";
import { parseAssignmentUtcDate } from "../utils/assignmentDate";

export function createAssignmentTableColumns(
  page: number,
  pageSize: number,
): ColumnDefinition<AssignmentListItem>[] {
  return [
    {
      key: "no",
      header: "No.",
      sortable: false,
      testId: "no",
      render: (_row, rowIndex) => (page - 1) * pageSize + rowIndex + 1,
    },
    { key: "assetCode",  header: "Asset Code",   sortable: true, testId: "assetCode" },
    { key: "assetName",  header: "Asset Name",   sortable: true, testId: "assetName" },
    { key: "assignedTo", header: "Assigned to",  sortable: true, testId: "assignedTo" },
    { key: "assignedBy", header: "Assigned by",  sortable: true, testId: "assignedBy" },
    {
      key: "assignedDate",
      header: "Assigned Date",
      sortable: true,
      testId: "assignedDate",
      render: (row) => format(parseAssignmentUtcDate(row.assignedDate), "dd/MM/yyyy"),
    },
    {
      key: "state",
      header: "State",
      sortable: true,
      testId: "state",
      render: (row) => formatAssignmentState(row.state),
    },
    {
      key: "actions",
      header: "",
      width: "0px",
      className: "justify-end",
      render: (row) => (
        <AssignmentActionCell assignment={row} />
      ),
    },
  ];
}
