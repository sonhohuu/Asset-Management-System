import { AuthContext, type AuthUser } from "@/contexts/AuthContext";
import { authApi } from "@/features/auth/api/auth.api";
import type { SignInResponse } from "@/features/auth/types/auth.types";
import { restoreAuthFromLocal } from "@/helpers/restoreAuthProvider";
import { removeLocalStorage, setLocalStorage } from "@/stores/localStorageProvider";
// import { removeSessionStorage, setSessionStorage } from "@/stores/sessionStorageProvider";
import { useState, useCallback, useEffect, type ReactNode } from "react";

export function AuthProvider({ children }: { children: ReactNode }) {
    const [{ user, accessToken }, setAuth] = useState(() => restoreAuthFromLocal());

    function login(data: SignInResponse) {
        const resolvedLocation: AuthUser["location"] = data.location === 0 ? "HCM" : "HN";
        const resolvedRole: AuthUser["role"] = data.role === 0 ? "Admin" : "Staff";

        const authUser: AuthUser = {
            role: resolvedRole,
            location: resolvedLocation,
            hasChangedPasswordFirstTime: data.hasChangedPasswordFirstTime,
            username: data.username
        };

        setLocalStorage<string>("accessToken", data.accessToken);
        setLocalStorage<string>("username", data.username);
        setLocalStorage<string>("role", resolvedRole);
        setLocalStorage<string>("location", resolvedLocation);
        setLocalStorage<boolean>("hasChangedPasswordFirstTime", data.hasChangedPasswordFirstTime);

        setAuth({ user: authUser, accessToken: data.accessToken });
    }

    const logout = useCallback(() => {
        removeLocalStorage("accessToken");
        removeLocalStorage("username");
        removeLocalStorage("role");
        removeLocalStorage("location");
        removeLocalStorage("hasChangedPasswordFirstTime");

        setAuth({ user: null, accessToken: null });
    }, []);

    useEffect(() => {
        const handleAuthLogout = () => {
            logout();
        };

        const handleAuthRefresh = (event: Event) => {
            const customEvent = event as CustomEvent<{ accessToken: string }>;
            const newAccessToken = customEvent.detail?.accessToken;
            if (!newAccessToken) {
                return;
            }

            setLocalStorage<string>("accessToken", newAccessToken);
            setAuth((current) => ({
                user: current.user,
                accessToken: newAccessToken,
            }));
        };

        window.addEventListener("auth:logout", handleAuthLogout);
        window.addEventListener("auth:refresh", handleAuthRefresh);

        return () => {
            window.removeEventListener("auth:logout", handleAuthLogout);
            window.removeEventListener("auth:refresh", handleAuthRefresh);
        };
    }, [logout]);

    function setHasChangedPasswordFirstTime() {
        setLocalStorage<boolean>("hasChangedPasswordFirstTime", true);
        const authUser: AuthUser = {
            role: user!.role,
            username: user!.username,
            location: user!.location,
            hasChangedPasswordFirstTime: true,
        };

        setAuth({ user: authUser, accessToken: accessToken });
    }   

    async function isAuthenticated(): Promise<boolean> {
        if (!accessToken || !user) {
            try {
                const data = await authApi.refreshToken();

                const resolvedLocation: AuthUser["location"] = data.data.location === 0 ? "HCM" : "HN";
                const resolvedRole: AuthUser["role"] = data.data.role === 0 ? "Admin" : "Staff";

                setLocalStorage<string>("accessToken", data.data.accessToken);
                setLocalStorage<string>("username", data.data.username);
                setLocalStorage<string>("role", resolvedRole);
                setLocalStorage<string>("location", resolvedLocation);
                setLocalStorage<boolean>("hasChangedPasswordFirstTime", data.data.hasChangedPasswordFirstTime);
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