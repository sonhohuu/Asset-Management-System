import z from "zod";

export const createCategorySchema = z
    .object({
        name: z
            .string()
            .trim()
            .min(1, "Category's name must not be empty!")
            .regex(
                /^[a-zA-Z0-9\s]+$/,
                "Category's name must not have special character!"
            )          
            .max(50, "Category's name must be less than 50 characters!"),
        prefix: z
            .string()
            .min(2, "Category's prefix must not be empty!")
            .max(2, "Category's prefix must be less than 3 characters!")
            .regex(
                /^[\p{L}]+$/u,
                "Category's prefix must not have number or special letter or space!"
                ) 
    })