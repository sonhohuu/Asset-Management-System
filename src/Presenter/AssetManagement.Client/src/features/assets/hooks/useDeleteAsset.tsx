import { useMutation } from "@tanstack/react-query";

import { assetApi } from "../api/asset.api";

export function useDeleteAsset() {
  return useMutation<void, Error, string>({
    mutationFn: (id: string) => assetApi.deleteAsset(id),
  });
}
