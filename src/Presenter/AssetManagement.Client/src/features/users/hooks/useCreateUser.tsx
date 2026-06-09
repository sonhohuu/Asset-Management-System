import { useMutation, useQueryClient } from "@tanstack/react-query";

import { userApi } from "../api/user.api";
import type { CreateUserFormValues } from "../schemas/user.schema";
import type { User } from "../types/user.types";

export function useCreateUser() {
  const queryClient = useQueryClient();

  return useMutation<User, Error, CreateUserFormValues>({
    mutationFn: (values) => userApi.createUser(values),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["users"] });
    },
  });
}
