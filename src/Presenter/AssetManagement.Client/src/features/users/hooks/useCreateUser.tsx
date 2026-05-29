import { useMutation } from "@tanstack/react-query";
import { userApi } from "../api/user.api";
import type { CreateUserFormValues, User } from "../types/user.types";

export function useCreateUser() {
  return useMutation<User, Error, CreateUserFormValues>({
    mutationFn: (values) => userApi.createUser(values),
  });
}
