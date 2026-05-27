export interface Paginate<T> {
  page: number;
  size: number;
  total: number;
  totalPages: number;
  items: T[];
}
