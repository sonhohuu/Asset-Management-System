export interface AssetListItem {
  id: string;
  assetCode: string;
  assetName: string;
  category: string;
  state: string;
  location: string;
}

export interface GetAssetListParams {
  page?: number;
  pageSize?: number;
  search?: string;
  categoryIds?: string[];
  states?: string[];
  sortBy?: string;
  sortDir?: "asc" | "desc";
}

export type AssetState =
  | "Available"
  | "NotAvailable"
  | "Assigned"
  | "WaitingForRecycling"
  | "Recycled";

export interface Asset {
  id: string;
  assetCode: string;
  assetName: string;
  categoryId: string;
  categoryName: string;
  specification: string;
  installedDate: string;
  state: AssetState;
  location: string;
  historicalAssignments: HistoricalAssignment[];
}

export interface HistoricalAssignment {
  id: string;
  assignedDate: Date;
  assignedTo: string;
  assignedBy: string;
  returnedDate: Date | null;
}

export interface EditAssetRequest {
  name: string;
  specification: string;
  installedDate: Date;
  state: AssetState;
}

export interface CreateAssetRequest {
  name: string;
  categoryId: string;
  specification: string;
  installedDate: Date;
  state: number;
}

export type AssetQueryState = {
  search: string;
  states: string[];
  categories: string[];
  sortBy: GetAssetListParams["sortBy"];
  sortDir: GetAssetListParams["sortDir"];
  page: number;
  pageSize: number;
};

export type AssetHistoryQueryState = {
  page: number;
  pageSize: number;
  assetId: string;
};

