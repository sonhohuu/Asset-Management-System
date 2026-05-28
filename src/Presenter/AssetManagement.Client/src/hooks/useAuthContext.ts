import { AuthContext, type AuthContextValue } from "@/contexts/AuthContext";
import { useContext } from "react";

export function useAuthContext(): AuthContextValue {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error("useAuthContext must be used within an <AuthProvider>");
    }
    return context;
}