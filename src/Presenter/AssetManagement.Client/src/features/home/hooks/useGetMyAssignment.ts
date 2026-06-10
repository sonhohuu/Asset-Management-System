import { useQuery } from "@tanstack/react-query";

import { myAssignmentApi } from "../api/myAssignment.api";

export function useGetMyAssignment(id: string) {
  return useQuery({
    queryKey: ["my-assignment", id],
    queryFn: () => myAssignmentApi.getMyAssignmentById(id),
    enabled: !!id,
  });
}
