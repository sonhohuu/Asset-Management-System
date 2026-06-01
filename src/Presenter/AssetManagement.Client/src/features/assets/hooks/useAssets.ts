import { useQuery } from "@tanstack/react-query";
import { assetsMock } from "../data/assets.mock"; // TODO replace this with real asset list API
import type { GetAssetListParams } from "../types/asset.types";

export function useAssets(params: GetAssetListParams) {
  return useQuery({
    queryKey: ["assets", params],
    queryFn: async () => {
      const { search, states, categories, sortBy, sortDir, page = 1, pageSize = 5 } = params;

      let items = [...assetsMock];

      if (search) {
        const q = search.toLowerCase();
        items = items.filter(
          (a) => a.assetCode.toLowerCase().includes(q) || a.assetName.toLowerCase().includes(q),
        );
      }

      if (states && states.length > 0) {
        items = items.filter((a) => states.includes(a.state));
      }

      if (categories && categories.length > 0) {
        items = items.filter((a) => categories.includes(a.category));
      }

      if (sortBy) {
        items.sort((a, b) => {
          const av = a[sortBy as keyof typeof a] ?? "";
          const bv = b[sortBy as keyof typeof b] ?? "";
          const cmp = String(av).localeCompare(String(bv));
          return sortDir === "desc" ? -cmp : cmp;
        });
      }

      const totalCount = items.length;
      const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));
      const start = (page - 1) * pageSize;

      return {
        items: items.slice(start, start + pageSize),
        page,
        pageSize,
        totalCount,
        totalPages,
      };
    },
  });
}
