import { useQuery } from "@tanstack/react-query";

import { assignmentApi } from "../api/assignment.api";
import type { GetAssignmentListParams } from "../types/assignment.types";

export function useAssignments(params: GetAssignmentListParams) {
  return useQuery({
    queryKey: ["assignments", params],
    queryFn: () => assignmentApi.getAssignments(params),
  });
}
