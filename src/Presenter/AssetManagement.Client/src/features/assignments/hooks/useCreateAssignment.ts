import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { CreateAssignmentFormValues } from "../schemas/assignment.schema";
import { assignmentApi } from "../api/assignment.api";

export function useCreateAssignment() {
    const queryClient = useQueryClient();

    return useMutation<object, Error, CreateAssignmentFormValues>({
        mutationFn: (values) => assignmentApi.createAssignment(values),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ["assignments"]})
        }
    })
}