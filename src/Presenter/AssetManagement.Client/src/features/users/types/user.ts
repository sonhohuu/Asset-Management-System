export interface UserListItem {
  id: string;
  staffCode: string;
  fullName: string;
  username: string;
  joinedDate: string;
  type: 'Admin' | 'Staff';
}

export interface GetUserListParams {
  page?: number;
  pageSize?: number;
  search?: string;
  type?: 'Admin' | 'Staff';
  sortBy?: string;
  sortDir?: 'asc' | 'desc';
}
