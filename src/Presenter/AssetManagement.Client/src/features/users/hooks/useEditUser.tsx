import { useState } from "react";

import { userApi } from "../api/user.api";
import type { EditUserFormValues } from "../schemas/user.schema";
import type { User } from "../types/user.types";

interface UseEditUserResult {
  mutate: (
    params: { id: string; values: EditUserFormValues },
    callbacks?: {
      onSuccess?: (data: User) => void;
      onError?: (error: Error) => void;
    },
  ) => Promise<void>;
  isPending: boolean;
}

export function useEditUser(): UseEditUserResult {
  const [isPending, setIsPending] = useState(false);

  async function mutate(
    { id, values }: { id: string; values: EditUserFormValues },
    callbacks?: {
      onSuccess?: (data: User) => void;
      onError?: (error: Error) => void;
    },
  ) {
    setIsPending(true);
    try {
      const data = await userApi.updateUser(id, values);
      callbacks?.onSuccess?.(data);
    } catch (error) {
      callbacks?.onError?.(error as Error);
    } finally {
      setIsPending(false);
    }
  }

  return { mutate, isPending };
}
