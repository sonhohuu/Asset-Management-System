import z from "zod";

export const createCategorySchema = z
    .object({
        name: z
            .string()
            .trim()
            .min(1, "Category's name must not be empty!")
            .min(2, "Category's name must be more than 2 characters!")
            .regex(
                /^[\p{L}\p{N}\s]+$/u,
                "Category's name must not have special character!"
            )          
            .max(50, "Category's name must be less than 50 characters!"),
        prefix: z
            .string()
            .min(1, "Category's prefix must not be empty!")
            .min(2, "Category's prefix must be 2 characters!")
            .max(2, "Category's prefix must be 2 characters!")
            .regex(
                /^[a-zA-Z]+$/,
                "Category's prefix must not have number or special letter or space!"
                ) 
    })