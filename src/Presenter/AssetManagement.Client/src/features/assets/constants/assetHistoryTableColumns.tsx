import type { ColumnDefinition } from "@/shared/components/DataTable";
import type { HistoricalAssignment } from "../types/asset.types";

export const assetHistoryTableColumns: ColumnDefinition<HistoricalAssignment>[] =
  [
    {
      key: "assignedDate",
      header: "Date",
      render: (row) => new Date(row.assignedDate).toLocaleDateString("en-GB"),
    },
    { key: "assignedTo", header: "Assigned to" },
    { key: "assignedBy", header: "Assigned by" },
    {
      key: "returnedDate",
      header: "Returned Date",
      headerClassName: "border-b-2 border-zinc-600",
      className: "border-b border-zinc-300",
      render: (row) => {
        if (!row.returnedDate) return "";
        const date = new Date(row.returnedDate);
        if (date.getFullYear() <= 1) return "";
        return date.toLocaleDateString("en-GB");
      },
    },
  ];
