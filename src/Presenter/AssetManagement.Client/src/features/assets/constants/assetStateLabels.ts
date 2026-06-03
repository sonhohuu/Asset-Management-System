import type { AssetState } from "../types/asset.types";

export const ASSET_STATE_LABELS: Record<AssetState, string> = {
  Available:           "Available",
  NotAvailable:        "Not available",
  Assigned:            "Assigned",
  WaitingForRecycling: "Waiting for recycling",
  Recycled:            "Recycled",
};

export function formatAssetState(state: string): string {
  return ASSET_STATE_LABELS[state as AssetState] ?? state;
}
