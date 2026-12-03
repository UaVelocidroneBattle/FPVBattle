import { useEffect } from "react";

const LIVE_REFRESH_INTERVAL_MS = 10 * 60 * 1000;

/**
 * Keeps a running day's board fresh: refreshes on an interval while the page is visible,
 * and at once when the pilot comes back to the tab, since a hidden or sleeping tab misses its ticks.
 */
export function useLiveRefresh(refresh: () => void, live: boolean) {
    useEffect(() => {
        if (!live) return;

        const refreshWhenVisible = () => {
            if (document.visibilityState === "visible") refresh();
        };

        const interval = setInterval(refreshWhenVisible, LIVE_REFRESH_INTERVAL_MS);
        document.addEventListener("visibilitychange", refreshWhenVisible);

        return () => {
            clearInterval(interval);
            document.removeEventListener("visibilitychange", refreshWhenVisible);
        };
    }, [refresh, live]);
}
