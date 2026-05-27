import { useState } from "react";
import { userApi } from "../api/user.api";

interface UseDeleteUserResult {
  mutate: (id: string) => Promise<void>;
  isLoading: boolean;
  error: Error | undefined;
}

export function useDeleteUser(): UseDeleteUserResult {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<Error | undefined>(undefined);

  async function mutate(id: string): Promise<void> {
    setIsLoading(true);
    setError(undefined);
    try {
      await userApi.deleteUser(id);
    } catch (err) {
      setError(err as Error);
      throw err; // re-throw để component bắt được
    } finally {
      setIsLoading(false);
    }
  }

  return { mutate, isLoading, error };
}
