import { z } from "zod";

export const editAssetSchema = z.object({
  name: z
    .string()
    .min(1, "Asset Name is required.")
    .max(50, "Asset Name must be at most 50 characters.")
    .regex(
      /^[\p{L}\p{N}\s\-/(),.]+$/u,
      "Asset Name contains invalid characters.",
    ),

  specification: z
    .string()
    .min(2, "Specification must be at least 2 characters.")
    .max(500, "Specification must be at most 500 characters."),

  installedDate: z.preprocess(
    (val) => val,
    z.date({ message: "Installed Date is required." }),
  ),

  state: z.enum(
    [
      "Available",
      "NotAvailable",
      "Assigned",
      "WaitingForRecycling",
      "Recycled",
    ],
    { message: "Invalid state." },
  ),
});

export type EditAssetFormValues = z.infer<typeof editAssetSchema>;

export const createAssetSchema = z.object({
  name: z
    .string()
    .min(1, "Asset Name is required.")
    .max(50, "Asset Name must be at most 50 characters.")
    .regex(
      /^[\p{L}\p{N}\s\-/(),.]+$/u,
      "Asset Name contains invalid characters.",
    ),

  categoryId: z.string().min(1, "Category is required."),

  specification: z
    .string()
    .max(500, "Specification must be at most 500 characters."),

  installedDate: z.preprocess(
    (val) => val,
    z.date({ message: "Installed Date is required." }),
  ),

  state: z.enum(["Available", "NotAvailable"], { message: "Invalid state." }),
});

export type CreateAssetFormValues = z.infer<typeof createAssetSchema>;
