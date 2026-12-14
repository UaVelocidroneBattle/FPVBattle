import { create } from 'zustand';
import {
    getApiComparisonHeadToHead,
    getApiComparisonPilots,
    getApiComparisonRivals,
} from '@/api/client';
import type { ComparablePilotModel, ComparisonRange, HeadToHeadModel, SuggestedRivalModel } from '@/api/client';
import { LoadingStates } from '@/lib/loadingStates';

/** One answer from the server, kept per request so going back to an earlier selection is instant. */
export interface Loadable<T> {
    state: LoadingStates;
    data: T | null;
    /** The HTTP status of a failed request, e.g. 404 for an unknown pilot. */
    status?: number;
}

export interface HeadToHeadQuery {
    cupId: string;
    pilot: string;
    rival: string;
    range: ComparisonRange;
}

export interface RivalsQuery {
    cupId: string;
    pilot: string;
    range: ComparisonRange;
}

interface ComparisonState {
    pilots: Record<string, Loadable<ComparablePilotModel[]>>;
    headToHeads: Record<string, Loadable<HeadToHeadModel>>;
    rivals: Record<string, Loadable<SuggestedRivalModel[]>>;
}

interface ComparisonActions {
    fetchPilots: (cupId: string) => Promise<void>;
    fetchHeadToHead: (query: HeadToHeadQuery) => Promise<void>;
    fetchRivals: (query: RivalsQuery) => Promise<void>;
}

type ComparisonStore = ComparisonState & ComparisonActions;

export const headToHeadKey = ({ cupId, pilot, rival, range }: HeadToHeadQuery) => `${cupId}|${pilot}|${rival}|${range}`;
export const rivalsKey = ({ cupId, pilot, range }: RivalsQuery) => `${cupId}|${pilot}|${range}`;

const IDLE = { state: 'Idle', data: null } as const;

/** Loads into one entry of a cache, skipping requests already made or under way. */
async function load<T>(
    entry: Loadable<T> | undefined,
    save: (value: Loadable<T>) => void,
    request: () => Promise<{ data?: T; response?: Response }>,
) {
    if (entry?.state === 'Loading' || entry?.state === 'Loaded') return;

    save({ state: 'Loading', data: null });
    try {
        const { data, response } = await request();
        save(data !== undefined
            ? { state: 'Loaded', data }
            : { state: 'Error', data: null, status: response?.status });
    } catch {
        save({ state: 'Error', data: null });
    }
}

export const useComparisonStore = create<ComparisonStore>()((set, get) => ({
    pilots: {},
    headToHeads: {},
    rivals: {},

    fetchPilots: (cupId) => load(
        get().pilots[cupId],
        (value) => set({ pilots: { ...get().pilots, [cupId]: value } }),
        () => getApiComparisonPilots({ query: { cupId } }),
    ),

    fetchHeadToHead: (query) => {
        const key = headToHeadKey(query);
        return load(
            get().headToHeads[key],
            (value) => set({ headToHeads: { ...get().headToHeads, [key]: value } }),
            () => getApiComparisonHeadToHead({ query: { cupId: query.cupId, pilot: query.pilot, rival: query.rival, range: query.range } }),
        );
    },

    fetchRivals: (query) => {
        const key = rivalsKey(query);
        return load(
            get().rivals[key],
            (value) => set({ rivals: { ...get().rivals, [key]: value } }),
            () => getApiComparisonRivals({ query: { cupId: query.cupId, pilot: query.pilot, range: query.range } }),
        );
    },
}));

export const useComparablePilots = (cupId: string | undefined): Loadable<ComparablePilotModel[]> =>
    useComparisonStore((state) => (cupId && state.pilots[cupId]) || IDLE);

export const useHeadToHead = (query: HeadToHeadQuery | null): Loadable<HeadToHeadModel> =>
    useComparisonStore((state) => (query && state.headToHeads[headToHeadKey(query)]) || IDLE);

export const useSuggestedRivals = (query: RivalsQuery | null): Loadable<SuggestedRivalModel[]> =>
    useComparisonStore((state) => (query && state.rivals[rivalsKey(query)]) || IDLE);
