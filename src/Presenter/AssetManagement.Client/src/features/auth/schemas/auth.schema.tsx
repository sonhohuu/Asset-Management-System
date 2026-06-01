import { z } from "zod";


export const loginSchema = z.object({
    username: z
        .string()
        .min(1, "Username is required."),

    password: z 
        .string()
        .min(1, "Password is required.")
        .min(8, "Password must be at least 8 characters.")
});

export const changePasswordFirstTimeSchema = z.object({
    newPassword: z
        .string()
        .min(1, "New password is required.")
        .min(8, "New password must be at least 8 characters.")
        .regex(/[A-Z]/, "Password must contain at least one uppercase letter")
        .regex(/[a-z]/, "Password must contain at least one lowercase letter")
        .regex(
            /[^A-Za-z0-9]/,
            "Password must contain at least one special character",
        ),
})