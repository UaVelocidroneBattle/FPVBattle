import { create } from "zustand";
import {
    getApiAuthMe,
    postApiAuthGoogle,
    postApiAuthLogout,
    postApiAuthRefresh,
} from "@/api/client";
import type { AuthTokensModel, CurrentUserModel } from "@/api/client";
import { LoadingStates } from "@/lib/loadingStates";

const REFRESH_TOKEN_KEY = "auth.refreshToken";

/** Refresh slightly before the access token actually expires. */
const EXPIRY_MARGIN_MS = 30_000;

export interface AuthState {
    user: CurrentUserModel | null;
    accessToken: string | null;
    accessTokenExpiresAt: number | null;
    state: LoadingStates;
}

export interface AuthActions {
    loginWithGoogle: (idToken: string) => Promise<void>;
    logout: () => Promise<void>;
    /** Restores the session from the stored refresh token on app start. */
    restore: () => Promise<void>;
    /** Returns a non-expired access token, refreshing when needed; null when signed out. */
    getValidAccessToken: () => Promise<string | null>;
}

export type AuthStore = AuthState & AuthActions;

export const useAuthStore = create<AuthStore>()((set, get) => {
    const applyTokens = (tokens: AuthTokensModel) => {
        localStorage.setItem(REFRESH_TOKEN_KEY, tokens.refreshToken);
        set({
            accessToken: tokens.accessToken,
            accessTokenExpiresAt: Date.parse(tokens.accessTokenExpiresAt),
        });
    };

    const clearSession = () => {
        localStorage.removeItem(REFRESH_TOKEN_KEY);
        set({ user: null, accessToken: null, accessTokenExpiresAt: null });
    };

    // Refresh tokens are rotated server-side and valid only once. Every tab shares the
    // token through localStorage, so it is read fresh on each attempt.
    const refreshWithStoredToken = async (): Promise<boolean> => {
        const refreshToken = localStorage.getItem(REFRESH_TOKEN_KEY);
        if (!refreshToken) {
            // Another tab signed out or lost the session: drop the stale tokens this tab still holds
            if (get().accessToken !== null) clearSession();
            return false;
        }

        try {
            const response = await postApiAuthRefresh({ body: { refreshToken } });
            if (response.data) {
                applyTokens(response.data);
                return true;
            }

            // A 429 or 5xx keeps the session and is retried later
            if (response.response.status !== 401) return false;

            // Another tab rotated the token while this request was in flight: use its token
            if (localStorage.getItem(REFRESH_TOKEN_KEY) !== refreshToken) return refreshWithStoredToken();

            clearSession();
            return false;
        } catch {
            // Network error: keep the session and let a later call retry
            return false;
        }
    };

    // Concurrent callers in this tab share a single in-flight refresh.
    let refreshPromise: Promise<boolean> | null = null;

    const refresh = (): Promise<boolean> => {
        refreshPromise ??= refreshWithStoredToken().finally(() => {
            refreshPromise = null;
        });
        return refreshPromise;
    };

    return {
        user: null,
        accessToken: null,
        accessTokenExpiresAt: null,
        state: "Idle",

        loginWithGoogle: async (idToken: string) => {
            set({ state: "Loading" });
            try {
                const response = await postApiAuthGoogle({ body: { idToken } });
                if (!response.data) throw new Error("Sign-in was rejected");
                applyTokens(response.data);

                const me = await getApiAuthMe();
                if (!me.data) throw new Error("Failed to load the signed-in user");
                set({ user: me.data, state: "Loaded" });
            } catch {
                clearSession();
                set({ state: "Error" });
            }
        },

        logout: async () => {
            const refreshToken = localStorage.getItem(REFRESH_TOKEN_KEY);
            if (refreshToken) {
                try {
                    await postApiAuthLogout({ body: { refreshToken } });
                } catch {
                    // Best effort — the local session is cleared regardless
                }
            }
            clearSession();
            set({ state: "Idle" });
        },

        restore: async () => {
            if (!localStorage.getItem(REFRESH_TOKEN_KEY)) return;

            set({ state: "Loading" });
            if (!(await refresh())) {
                set({ state: "Idle" });
                return;
            }

            const me = await getApiAuthMe();
            set(me.data ? { user: me.data, state: "Loaded" } : { state: "Idle" });
        },

        getValidAccessToken: async () => {
            const { accessToken, accessTokenExpiresAt } = get();
            const stillValid =
                accessToken !== null &&
                accessTokenExpiresAt !== null &&
                Date.now() < accessTokenExpiresAt - EXPIRY_MARGIN_MS;

            if (stillValid) return accessToken;

            return (await refresh()) ? get().accessToken : null;
        },
    };
});
