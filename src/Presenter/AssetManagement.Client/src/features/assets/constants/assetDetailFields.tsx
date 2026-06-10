import type { DetailField } from "@/shared/components/DetailDialog";
import type { Asset, HistoricalAssignment } from "../types/asset.types";
import { formatAssetState } from "./assetStateLabels";
import { AssetHistoryTable } from "../components/AssetHistoryTable";

export const assetDetailFields: DetailField<Asset>[] = [
  { label: "Asset Code", key: "assetCode" },
  { label: "Asset Name", key: "assetName" },
  { label: "Category", key: "categoryName" },
  { label: "Installed Date", key: "installedDate" },
  { label: "State", key: "state", render: (value) => formatAssetState(String(value)) },
  { label: "Location", key: "location" },
  { label: "Specification", key: "specification" },
  {
    label: "History",
    key: "historicalAssignments",
    render: (assignments) => <AssetHistoryTable assignments={assignments as HistoricalAssignment[]} />,
  },
];
