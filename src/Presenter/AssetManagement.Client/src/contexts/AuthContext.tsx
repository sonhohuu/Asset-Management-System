import type { SignInResponse } from "@/features/auth/types/auth.types";
import { createContext } from "react";

export interface AuthUser {
    role: "Admin" | "Staff";
    location: "HCM" | "HN",
    hasChangedPasswordFirstTime: boolean,
    username: string
}

export interface AuthContextValue {
    user: AuthUser | null;
    accessToken: string | null;
    isAuthenticated: () => Promise<boolean>;
    login: (data: SignInResponse) => void;
    setHasChangedPasswordFirstTime: () => void;
    logout: () => void;
}

export const AuthContext = createContext<AuthContextValue | null>(null);
