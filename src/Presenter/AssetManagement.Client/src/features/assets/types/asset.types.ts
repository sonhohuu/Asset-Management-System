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
  categories?: string[];
  states?: string[];
  sortBy?: string;
  sortDir?: "asc" | "desc";
}
