import { useQuery } from "@tanstack/react-query";
import { assetApi } from "../api/asset.api";

export function useGetAsset(id: string) {
  return useQuery({
    queryKey: ["asset", id],
    queryFn:  () => assetApi.getAssetById(id),
    enabled:  !!id,
  });
}