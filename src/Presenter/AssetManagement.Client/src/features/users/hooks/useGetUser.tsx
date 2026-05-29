import { useQuery } from "@tanstack/react-query";
import { userApi } from "../api/user.api";

export function useGetUser(id: string) {
  return useQuery({
    queryKey: ["user", id],
    queryFn: () => userApi.getUserById(id),
    enabled: !!id,
  });
}
