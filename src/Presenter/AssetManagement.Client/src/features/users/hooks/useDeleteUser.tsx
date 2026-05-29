import { useMutation } from "@tanstack/react-query";
import { userApi } from "../api/user.api";

export function useDeleteUser() {
  return useMutation<void, Error, string>({
    mutationFn: (id: string) => userApi.deleteUser(id),
  });
}
