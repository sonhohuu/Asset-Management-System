import { AuthContext, type AuthUser } from "@/contexts/AuthContext";
import { authApi } from "@/features/auth/api/auth.api";
import type { SignInResponse } from "@/features/auth/types/auth.types";
import { restoreAuthFromSession } from "@/helpers/restoreAuthProvider";
import { removeSessionStorage, setSessionStorage } from "@/stores/sessionStorageProvider";
import { useState, type ReactNode } from "react";

export function AuthProvider({ children }: { children: ReactNode }) {
    const [{ user, accessToken }, setAuth] = useState(() => restoreAuthFromSession());

    function login(data: SignInResponse) {
        const resolvedLocation: AuthUser["location"] = data.location === 0 ? "HCM" : "HN";
        const resolvedRole: AuthUser["role"] = data.role === 0 ? "Admin" : "Staff";

        const authUser: AuthUser = {
            role: resolvedRole,
            location: resolvedLocation,
            hasChangedPasswordFirstTime: data.hasChangedPasswordFirstTime,
            username: data.username
        };

        setSessionStorage<string>("accessToken", data.accessToken);
        setSessionStorage<string>("username", data.username);
        setSessionStorage<string>("role", resolvedRole);
        setSessionStorage<string>("location", resolvedLocation);
        setSessionStorage<boolean>("hasChangedPasswordFirstTime", data.hasChangedPasswordFirstTime);

        setAuth({ user: authUser, accessToken: data.accessToken });
    }

    function logout() {
        removeSessionStorage("accessToken");
        removeSessionStorage("username");
        removeSessionStorage("role");
        removeSessionStorage("location");
        removeSessionStorage("hasChangedPasswordFirstTime");

        setAuth({ user: null, accessToken: null });
    }

    function setHasChangedPasswordFirstTime() {
        setSessionStorage<boolean>("hasChangedPasswordFirstTime", true);
        const authUser: AuthUser = {
            role: user!.role,
            username: user!.username,
            location: user!.location,
            hasChangedPasswordFirstTime: true,
        };

        setAuth({ user: authUser, accessToken: accessToken });
    }   

    async function isAuthenticated(): Promise<boolean> {
        console.log(!!accessToken && !!user);
        if (!accessToken || !user) {
            try {
                const data = await authApi.refreshToken();

                const resolvedLocation: AuthUser["location"] = data.data.location === 0 ? "HCM" : "HN";
                const resolvedRole: AuthUser["role"] = data.data.role === 0 ? "Admin" : "Staff";

                setSessionStorage<string>("accessToken", data.data.accessToken);
                setSessionStorage<string>("username", data.data.username);
                setSessionStorage<string>("role", resolvedRole);
                setSessionStorage<string>("location", resolvedLocation);
                setSessionStorage<boolean>("hasChangedPasswordFirstTime", data.data.hasChangedPasswordFirstTime);
                const authUser: AuthUser = {
                    role: resolvedRole,
                    location: resolvedLocation,
                    hasChangedPasswordFirstTime: data.data.hasChangedPasswordFirstTime,
                    username: data.data.username
                };
                setAuth({ user: authUser, accessToken: data.data.accessToken });
                return true;
            } catch (error) {
                console.log(error);
                return false;
            }
        }
        return true;
    }

    return (
        <AuthContext.Provider
            value={{
                user,
                accessToken,
                isAuthenticated,
                login,
                setHasChangedPasswordFirstTime,
                logout,
            }}
        >
            {children}
        </AuthContext.Provider>
    );
}