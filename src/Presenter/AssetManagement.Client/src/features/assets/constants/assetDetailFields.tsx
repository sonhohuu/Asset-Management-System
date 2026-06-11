import type { DetailField } from "@/shared/components/DetailDialog";
import type { Asset } from "../types/asset.types";
import { formatAssetState } from "./assetStateLabels";
import { AssetHistorySection } from "../components/AssetHistorySection";

export const assetDetailFields: DetailField<Asset>[] = [
  { label: "Asset Code", key: "assetCode" },
  { label: "Asset Name", key: "assetName" },
  { label: "Category", key: "categoryName" },
  { label: "Installed Date", key: "installedDate" },
  {
    label: "State",
    key: "state",
    render: (value) => formatAssetState(String(value)),
  },
  { label: "Location", key: "location" },
  { label: "Specification", key: "specification" },
  {
    label: "History",
    key: "id",
    render: (id) => <AssetHistorySection assetId={String(id)} />,
  },
];
