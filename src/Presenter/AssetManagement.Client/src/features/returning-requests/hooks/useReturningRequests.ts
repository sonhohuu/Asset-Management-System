import { useQuery } from "@tanstack/react-query";

import { returningRequestApi } from "../api/returningRequest.api";
import type { GetReturningRequestListParams } from "../types/returningRequest.types";

export function useReturningRequests(params: GetReturningRequestListParams) {
  return useQuery({
    queryKey: ["returning-requests", params],
    queryFn: () => returningRequestApi.getReturningRequests(params),
  });
}
