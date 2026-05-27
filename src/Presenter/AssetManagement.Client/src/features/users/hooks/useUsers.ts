import { useQuery } from '@tanstack/react-query';
import { userApi } from '../api/user.api';
import type { GetUsersRequest } from '../types/user.types';

export function useUsers(params: GetUsersRequest) {
  return useQuery({
    queryKey: ['users', params],
    queryFn: () => userApi.getUsers(params),
  });
}
