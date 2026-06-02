import { useQuery } from "@tanstack/react-query";
import { assetApi } from "../api/asset.api";
import type { GetAssetListParams } from "../types/asset.types";

export function useAssets(params: GetAssetListParams) {
  return useQuery({
    queryKey: ["assets", params],
    queryFn:  () => assetApi.getAssets(params),
  });
}
