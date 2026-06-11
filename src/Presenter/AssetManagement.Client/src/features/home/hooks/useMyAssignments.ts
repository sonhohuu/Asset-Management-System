import { useQuery } from "@tanstack/react-query";

import { myAssignmentApi } from "../api/myAssignment.api";
import type { GetMyAssignmentListParams } from "../types/myAssignment.types";

export function useMyAssignments(params: GetMyAssignmentListParams) {
  return useQuery({
    queryKey: ["my-assignments", params],
    queryFn: () => myAssignmentApi.getMyAssignments(params),
  });
}
