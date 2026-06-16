import { format } from "date-fns";

import type { ColumnDefinition } from "@/shared/components/DataTable";

import { ReturningRequestActionCell } from "../components/ReturningRequestActionCell";
import type { ReturningRequestListItem } from "../types/returningRequest.types";
import { formatReturningRequestState } from "./returningRequestStateLabels";

function formatDate(value: string | null): string {
  return value ? format(new Date(value), "dd/MM/yyyy") : "";
}

export function createReturningRequestTableColumns(
  page: number,
  pageSize: number,
): ColumnDefinition<ReturningRequestListItem>[] {
  return [
    {
      key: "no",
      header: "No.",
      testId: "sortNo",
      render: (_row, index) => (page - 1) * pageSize + index + 1,
    },
    {
      key: "assetCode",
      header: "Asset Code",
      sortable: true,
      testId: "sortAssetCode",
    },
    {
      key: "assetName",
      header: "Asset Name",
      sortable: true,
      testId: "sortAssetName",
    },
    {
      key: "requestedBy",
      header: "Requested by",
      sortable: true,
      testId: "sortRequestedBy",
    },
    {
      key: "assignedDate",
      header: "Assigned Date",
      sortable: true,
      testId: "sortAssignedDate",
      render: (row) => formatDate(row.assignedDate),
    },
    {
      key: "acceptedBy",
      header: "Accepted by",
      sortable: true,
      testId: "sortAcceptedBy",
      render: (row) => row.acceptedBy ?? "",
    },
    {
      key: "returnedDate",
      header: "Returned Date",
      sortable: true,
      testId: "sortReturnedDate",
      render: (row) => formatDate(row.returnedDate),
    },
    {
      key: "state",
      header: "State",
      sortable: true,
      testId: "sortState",
      render: (row) => (
        <span data-testid="stateLbl">
          {formatReturningRequestState(row.state)}
        </span>
      ),
    },
    {
      key: "actions",
      header: "",
      width: "0px",
      showHeaderBorder: false,
      render: (row) => <ReturningRequestActionCell request={row} />,
    },
  ];
}
