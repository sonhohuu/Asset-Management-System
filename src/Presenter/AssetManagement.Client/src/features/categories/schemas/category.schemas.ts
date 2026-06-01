import z from "zod";

export const createCategorySchema = z
    .object({
        name: z
            .string()
            .min(1, "Category's name must not be empty!")
            .max(50, "Category's name must be less than 50 characters!"),
        prefix: z
            .string()
            .min(1, "Category's name must not be empty!")
            .max(3, "Category's name must be less than 3 characters!")    
    })