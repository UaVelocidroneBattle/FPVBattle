import { useEffect } from "react";
import { useAuthStore } from "@/store/authStore";
import { useSupportChatStore } from "@/store/supportChatStore";

/** Loads whether the support chat is on, again whenever the user signs in or out. */
export function useSupportChatSync() {
    const userId = useAuthStore((state) => state.user?.id ?? null);

    useEffect(() => {
        useSupportChatStore.getState().fetchStatus(userId);
    }, [userId]);
}
