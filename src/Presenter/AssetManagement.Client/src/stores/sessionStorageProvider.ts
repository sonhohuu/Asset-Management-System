// =========================
// SESSION STORAGE FUNCTIONS
// =========================

/**
    * Set sessionStorage item
    */
export function setSessionStorage<T>(key: string, value: T): void {
    if (typeof value === "string") sessionStorage.setItem(key, value); 
    else sessionStorage.setItem(key, JSON.stringify(value));
}

/**
    * Get sessionStorage item
    */
export function getSessionStorage<T>(key: string): T | null {
    const value = sessionStorage.getItem(key);

    if (!value) return null;

    try {
        return JSON.parse(value) as T;
    } catch {
        return value as T;
    }
}

/**
    * Remove sessionStorage item
    */
export function removeSessionStorage(key: string): void {
    sessionStorage.removeItem(key);
}

/**
 * Clear sessionStorage
 */
export function clearSessionStorage(): void {
    sessionStorage.clear();
}

/**
 * Check sessionStorage item exists
 */
export function hasSessionStorage(key: string): boolean {
    return sessionStorage.getItem(key) !== null;
}
