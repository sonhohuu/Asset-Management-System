import type { AuthUser } from "@/contexts/AuthContext";
import { getLocalStorage } from "@/stores/localStorageProvider";
// import { getSessionStorage } from "@/stores/sessionStorageProvider";

export function restoreAuthFromLocal(): { user: AuthUser | null; accessToken: string | null } {
    const accessToken = getLocalStorage<string>("accessToken");
    const role = getLocalStorage<string>("role") as AuthUser["role"] | null;
    const location = getLocalStorage<string>("location") as AuthUser["location"] | null;
    const username = getLocalStorage<string>("username") as AuthUser["username"] | null;
    const hasChangedPasswordFirstTime = getLocalStorage<boolean>("hasChangedPasswordFirstTime");

    if (accessToken && role && location && username && hasChangedPasswordFirstTime !== null) {
    return {
            accessToken,
            user: { role, location, hasChangedPasswordFirstTime, username },
        };
    }

    return { user: null, accessToken: null };
}