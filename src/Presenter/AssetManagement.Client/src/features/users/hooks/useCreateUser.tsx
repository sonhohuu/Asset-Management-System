import { useState } from "react";

import { userApi } from "../api/user.api";
import type { CreateUserFormValues, User } from "../types/user.types";

interface UseCreateUserResult {
  mutate: (
    values: CreateUserFormValues,
    callbacks?: {
      onSuccess?: (data: User) => void;
      onError?: (error: Error) => void;
    },
  ) => Promise<void>;
  isPending: boolean;
}

export function useCreateUser(): UseCreateUserResult {
  const [isPending, setIsPending] = useState(false);

  async function mutate(
    values: CreateUserFormValues,
    callbacks?: {
      onSuccess?: (data: User) => void;
      onError?: (error: Error) => void;
    },
  ) {
    setIsPending(true);
    try {
      const data = await userApi.createUser(values);
      callbacks?.onSuccess?.(data);
    } catch (error) {
      callbacks?.onError?.(error as Error);
    } finally {
      setIsPending(false);
    }
  }

  return { mutate, isPending };
}
