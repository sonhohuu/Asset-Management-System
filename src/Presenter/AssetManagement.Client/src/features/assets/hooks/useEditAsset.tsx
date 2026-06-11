import { useMutation, useQueryClient } from "@tanstack/react-query";

import { assetApi } from "../api/asset.api";
import type { EditAssetFormValues } from "../schemas/asset.schema";

export function useEditAsset() {
  const queryClient = useQueryClient();

  return useMutation<void, Error, { id: string; values: EditAssetFormValues }>({
    mutationFn: ({ id, values }) => assetApi.updateAsset(id, values),
    onSuccess: (_, { id }) => {
      queryClient.invalidateQueries({ queryKey: ["asset", id] });
      queryClient.invalidateQueries({ queryKey: ["assets"] });
    },
  });
}
