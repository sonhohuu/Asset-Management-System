import type { ColumnDefinition } from "@/shared/components/DataTable";
import type { AssetListItem } from "../types/asset.types";
import { AssetActionCell } from "../components/AssetActionCell";

const STATUS_DISPLAY: Record<string, string> = {
  Assigned:            "Assigned",
  Available:           "Available",
  NotAvailable:        "Not Available",
  WaitingForRecycling: "Waiting for Recycling",
  Recycled:            "Recycled",
};

export const assetTableColumns: ColumnDefinition<AssetListItem>[] = [
  { key: "assetCode",  header: "Asset Code", sortable: true },
  { key: "assetName",  header: "Asset Name", sortable: true },
  { key: "category",   header: "Category",   sortable: true, className: "hidden md:table-cell" },
  { key: "state",      header: "State",      sortable: true, render: (a) => STATUS_DISPLAY[a.state] ?? a.state },
  {
    key: "actions",
    header: "",
    width: "0px",
    className: "justify-end",
    render: (asset) => <AssetActionCell asset={asset} />,
  },
];
