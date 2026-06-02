import { useMutation } from "@tanstack/react-query";
import { userApi } from "../api/user.api";
import type { CreateUserFormValues, User } from "../types/user.types";
import { useQueryClient } from "@tanstack/react-query";

export function useCreateUser() {
  const queryClient = useQueryClient();

  return useMutation<User, Error, CreateUserFormValues>({
    mutationFn: (values) => userApi.createUser(values),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["users"] });
    },
  });
}
