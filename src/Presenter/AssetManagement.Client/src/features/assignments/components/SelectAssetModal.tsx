import { useEffect, useState } from "react";

import { Spinner } from "@/components/ui/spinner";
import { useAssets } from "@/features/assets/hooks/useAssets";
import type {
  AssetListItem,
  AssetQueryState,
  GetAssetListParams,
} from "@/features/assets/types/asset.types";
import { AppPagination } from "@/shared/components/AppPagination";
import type { SortState } from "@/shared/components/DataTable";
import { SelectionPopover } from "@/shared/components/SelectionPopover";

import { selectAssetSelectionTableColumns } from "../constants/assetTableColumns";

import { SelectEntityFilters } from "./SelectEntityFilters";
import { SelectEntityTable } from "./SelectEntityTable";

const DEFAULT_QUERY_STATE: AssetQueryState = {
  search: "",
  states: [],
  categories: [],
  sortBy: "assetName",
  sortDir: "asc",
  page: 1,
  pageSize: 5,
};

type SelectAssetModalProps = {
  selectedAsset: AssetListItem | null;
  onSave: (asset: AssetListItem) => void;
  onCancel: () => void;
};

export function SelectAssetModal({
  selectedAsset,
  onSave,
  onCancel,
}: Readonly<SelectAssetModalProps>) {
  const [searchInput, setSearchInput] = useState("");
  const [queryState, setQueryState] =
    useState<AssetQueryState>(DEFAULT_QUERY_STATE);
  const [draftSelectedAsset, setDraftSelectedAsset] =
    useState<AssetListItem | null>(selectedAsset);

  useEffect(() => {
    setDraftSelectedAsset(selectedAsset);
  }, [selectedAsset]);

  const {
    data: result,
    isPending,
    isError,
    error,
  } = useAssets({
    search: queryState.search || undefined,
    sortBy: queryState.sortBy,
    sortDir: queryState.sortDir,
    states: ["Available"],
    page: queryState.page,
    pageSize: queryState.pageSize,
  });

  const sort: SortState | undefined =
    queryState.sortBy && queryState.sortDir
      ? {
          column: queryState.sortBy,
          direction: queryState.sortDir,
        }
      : undefined;

  function handleSearchSubmit() {
    setQueryState((current) => ({
      ...current,
      search: searchInput.trim(),
      page: 1,
    }));
  }

  function handleSortChange(nextSort: SortState | undefined) {
    const resolved = nextSort ?? {
      column: DEFAULT_QUERY_STATE.sortBy!,
      direction: DEFAULT_QUERY_STATE.sortDir!,
    };

    setQueryState((current) => ({
      ...current,
      sortBy: resolved.column as GetAssetListParams["sortBy"],
      sortDir: resolved.direction,
      page: 1,
    }));
  }

  function handlePageChange(page: number) {
    setQueryState((current) => ({
      ...current,
      page,
    }));
  }

  function handleSave() {
    if (!draftSelectedAsset) return;
    onSave(draftSelectedAsset);
  }

  return (
    <SelectionPopover
      saveId="selectAssetSaveBtn"
      cancelId="cancelBtn"
      onSave={handleSave}
      onCancel={onCancel}
      saveDisabled={isPending || isError || !draftSelectedAsset}
      footerContent={
        !isPending &&
        !isError && (
          <AppPagination
            className="flex-nowrap whitespace-nowrap gap-4"
            pageNumber={result?.page ?? 1}
            pageSize={result?.pageSize ?? queryState.pageSize}
            totalPages={result?.totalPages ?? 1}
            onPageChange={handlePageChange}
            onPageSizeChange={(pageSize) =>
              setQueryState((current) => ({
                ...current,
                pageSize,
                page: 1,
              }))
            }
          />
        )
      }
    >
      <div className="space-y-4">
        <SelectEntityFilters
          searchId="selectAssetSearchTxb"
          searchButtonId="selectAssetSearchBtn"
          title="Select Asset"
          search={searchInput}
          onSearchChange={setSearchInput}
          onSearchSubmit={handleSearchSubmit}
          className="mb-2"
        />

        {isPending && (
          <div className="flex items-center justify-center py-10">
            <Spinner className="mr-2" />
            <span>Loading assets...</span>
          </div>
        )}

        {isError && (
          <div className="rounded-md border border-destructive/30 bg-destructive/5 p-4">
            <p className="font-medium text-destructive">Failed to load assets.</p>
            <p className="mt-1 text-sm text-muted-foreground">
              {error instanceof Error ? error.message : "Unexpected error occurred."}
            </p>
          </div>
        )}

        {!isPending && !isError && (
          <SelectEntityTable<AssetListItem>
            data={result?.items ?? []}
            testId="create-assignment__select-user__table"
            columns={selectAssetSelectionTableColumns()}
            rowKey={(asset) => asset.id}
            sort={sort}
            onSort={handleSortChange}
            selectedItemId={draftSelectedAsset?.id ?? null}
            onSelectItem={setDraftSelectedAsset}
            containerClassName="max-h-[22rem] overflow-y-auto pr-1"
            emptyMessage="No assets found."
            className="mb-0"
          />
        )}
      </div>
    </SelectionPopover>
  );
}
