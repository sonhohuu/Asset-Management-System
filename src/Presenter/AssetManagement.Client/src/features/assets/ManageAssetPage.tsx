import { useState } from "react";
import { useLocation } from "react-router-dom";

import { Spinner } from "@/components/ui/spinner";
import { useCategories } from "@/features/categories/hooks/useCategories";
import { AppPage } from "@/shared/components/AppPage";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";

import { AssetDetailDialog } from "./components/AssetDetailDialog";
import {
  AssetFilters,
  DEFAULT_STATES,
  STATE_LABEL_TO_API,
} from "./components/AssetFilters";
import { AssetTable } from "./components/AssetTable";
import { useAssets } from "./hooks/useAssets";
import type { AssetListItem, GetAssetListParams } from "./types/asset.types";
import { useGetAsset } from "./hooks/useGetAsset";

type AssetQueryState = {
  search: string;
  states: string[];
  categories: string[];
  sortBy: GetAssetListParams["sortBy"];
  sortDir: GetAssetListParams["sortDir"];
  page: number;
  pageSize: number;
};

export function ManageAssetPage() {
  const location = useLocation();
  const newAsset = (location.state as { newAsset?: AssetListItem } | null)
    ?.newAsset;

  const [searchInput, setSearchInput] = useState("");

  const [queryState, setQueryState] = useState<AssetQueryState>({
    search: "",
    states: DEFAULT_STATES,
    categories: [],
    sortBy: "assetCode",
    sortDir: "asc",
    page: 1,
    pageSize: 5,
  });

  const [selectedAssetId, setSelectedAssetId] = useState<string | null>(null);
  const [isDetailOpen, setIsDetailOpen] = useState(false);

  const {
    data: selectedAsset,
    isPending: isDetailLoading,
    error: detailError,
  } = useGetAsset(selectedAssetId ?? "");

  const { data: categoriesResponse } = useCategories();
  const categoryOptions = (categoriesResponse?.data ?? []).map((c) => c.name);
  const categoryNameToId = Object.fromEntries(
    (categoriesResponse?.data ?? []).map((c) => [c.name, c.id]),
  );
  const selectedCategoryIds = queryState.categories
    .map((name) => categoryNameToId[name])
    .filter(Boolean) as string[];

  const apiStates = queryState.states.map(
    (label) => STATE_LABEL_TO_API[label] ?? label,
  );

  const {
    data: result,
    isPending,
    isError,
    isSuccess,
    error,
  } = useAssets({
    search: queryState.search || undefined,
    states: apiStates.length > 0 ? apiStates : undefined,
    categoryIds:
      selectedCategoryIds.length > 0 ? selectedCategoryIds : undefined,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortDir,
    page: queryState.page,
    pageSize: queryState.pageSize,
  });

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortDir
      ? { column: queryState.sortBy, direction: queryState.sortDir }
      : undefined;

  function handleSearchSubmit() {
    setQueryState((s) => ({ ...s, search: searchInput.trim(), page: 1 }));
  }

  function handleSortChange(nextSort: SortState | undefined) {
    setQueryState((s) => ({
      ...s,
      sortBy: nextSort?.column as AssetQueryState["sortBy"],
      sortDir: nextSort?.direction,
      page: 1,
    }));
  }

  function handlePageChange(page: number) {
    setQueryState((s) => ({ ...s, page }));
  }

  return (
    <AppPage title="Manage Asset" className="px-10 py-12">
      <h1 className="mb-4 text-xl font-semibold text-primary">Asset List</h1>

      <AssetFilters
        search={searchInput}
        selectedStates={queryState.states}
        selectedCategories={queryState.categories}
        categoryOptions={categoryOptions}
        onSearchChange={setSearchInput}
        onSearchSubmit={handleSearchSubmit}
        onStatesChange={(v) =>
          setQueryState((s) => ({ ...s, states: v, page: 1 }))
        }
        onCategoriesChange={(v) =>
          setQueryState((s) => ({ ...s, categories: v, page: 1 }))
        }
        className="mb-4"
      />

      {isPending && (
        <div className="flex items-center justify-center py-20">
          <Spinner className="mr-2" />
          <p className="text-muted-foreground">Loading assets...</p>
        </div>
      )}

      {isError && (
        <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
          <p className="font-medium text-destructive">Failed to load assets.</p>
          <p className="mt-1 text-sm text-muted-foreground">
            {error instanceof Error
              ? error.message
              : "Unexpected error occurred."}
          </p>
        </div>
      )}

      {isSuccess && (
        <>
          <AssetTable
            assets={
              newAsset
                ? [
                    newAsset,
                    ...result.items.filter((a) => a.id !== newAsset.id),
                  ]
                : result.items
            }
            sort={sort}
            onSort={handleSortChange}
            onRowClick={(asset) => {
              setSelectedAssetId(asset.id);
              setIsDetailOpen(true);
            }}
            className="mb-8"
          />
          <AppPagination
            pageNumber={result.page}
            pageSize={result.pageSize}
            totalPages={result.totalPages}
            onPageChange={handlePageChange}
            onPageSizeChange={(pageSize) =>
              setQueryState((s) => ({ ...s, pageSize, page: 1 }))
            }
          />
        </>
      )}

      <AssetDetailDialog
        open={isDetailOpen}
        asset={selectedAsset ?? null}
        onClose={() => setIsDetailOpen(false)}
        onCloseComplete={() => setSelectedAssetId(null)}
        isLoading={isDetailLoading}
        error={detailError instanceof Error ? detailError : null}
      />
    </AppPage>
  );
}
