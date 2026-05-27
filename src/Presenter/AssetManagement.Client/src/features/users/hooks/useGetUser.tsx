import { useEffect, useState } from "react";

import { userApi } from "../api/user.api";
import type { User } from "../types/user.types";

interface UseGetUserResult {
  data: User | undefined;
  isLoading: boolean;
  error: Error | undefined;
}

export function useGetUser(id: string): UseGetUserResult {
  const [data, setData] = useState<User | undefined>(undefined);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<Error | undefined>(undefined);

  useEffect(() => {
    if (!id) return;

    setIsLoading(true);
    setError(undefined);

    userApi
      .getUserById(id)
      .then(setData)
      .catch((err) => setError(err as Error))
      .finally(() => setIsLoading(false));
  }, [id]);

  return { data, isLoading, error };
}
