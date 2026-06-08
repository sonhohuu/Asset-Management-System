import { useMutation, useQueryClient } from "@tanstack/react-query";

import { assetApi } from "../api/asset.api";
import type { CreateAssetFormValues } from "../schemas/asset.schema";
import type { AssetListItem } from "../types/asset.types";

export function useCreateAsset() {
  const queryClient = useQueryClient();

  return useMutation<AssetListItem, Error, CreateAssetFormValues>({
    mutationFn: (values) => assetApi.createAsset(values),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["assets"] });
    },
  });
}
