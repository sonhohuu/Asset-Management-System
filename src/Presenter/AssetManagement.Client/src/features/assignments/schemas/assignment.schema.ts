import z from "zod";

export const createAssignmentSchema = z.object({
    userId: z
        .string()
        .min(1, "User is required."),
    assetId: z
        .string()
        .min(1, "Asset is required."),
    note: z
        .string()
        .min(1, "Note is required."),
    assignedDate: z
        .preprocess(
            (val) => val,
            z.date({ message: "Installed Date is required." }))
});

export type CreateAssignmentFormValues = z.infer<typeof createAssignmentSchema>;