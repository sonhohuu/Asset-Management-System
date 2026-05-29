import { useMutation } from "@tanstack/react-query";
import { userApi } from "../api/user.api";
import type { EditUserFormValues } from "../schemas/user.schema";
import type { User } from "../types/user.types";

export function useEditUser() {
  return useMutation<User, Error, { id: string; values: EditUserFormValues }>({
    mutationFn: ({ id, values }) => userApi.updateUser(id, values),
  });
}
