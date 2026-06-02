import type { DetailField } from "@/shared/components/DetailDialog";
import type { Asset } from "../types/asset.types";

export const assetDetailFields: DetailField<Asset>[] = [
  { label: "Asset Code", key: "assetCode" },
  { label: "Asset Name", key: "assetName" },
  { label: "Category", key: "categoryName" },
  { label: "Installed Date", key: "installedDate" },
  { label: "State", key: "state" },
  { label: "Location", key: "location" },
  { label: "Specification", key: "specification" },
];
