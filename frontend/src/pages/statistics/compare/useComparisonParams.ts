import { useSearchParams } from 'react-router-dom';
import { useCups } from '@/hooks/useCups';
import { useHighlightedPilot } from '@/hooks/useHighlightedPilot';
import { DEFAULT_RANGE, findRange, RangeOption } from './comparisonRanges';

const CUP = 'cup';
const PILOT = 'pilot';
const RIVAL = 'rival';
const RANGE = 'range';

/** Names used before the reference and the rival got their own roles. */
const LEGACY_PILOT = 'pilot1';
const LEGACY_RIVAL = 'pilot2';

export interface ComparisonParams {
    cupId: string | undefined;
    pilot: string | null;
    rival: string | null;
    range: RangeOption;
    setCup: (cupId: string) => void;
    setPilot: (pilot: string) => void;
    setRival: (rival: string) => void;
    setRange: (range: RangeOption) => void;
    swap: () => void;
}

/**
 * The selection on the compare pilots page, kept in the URL so every comparison can be
 * bookmarked or shared: /statistics/performance?cup=open-class&pilot=Jack&rival=Mia&range=6M
 *
 * The URL is the single source of truth. Missing values fall back to the first cup, the
 * signed-in user's own pilot and six months. Changing the selection replaces the history
 * entry: it is state, not navigation.
 */
export function useComparisonParams(): ComparisonParams {
    const [searchParams, setSearchParams] = useSearchParams();
    const { defaultCup, findCup } = useCups();
    const myPilot = useHighlightedPilot();

    const explicitPilot = searchParams.get(PILOT) ?? searchParams.get(LEGACY_PILOT);
    const rival = searchParams.get(RIVAL) ?? searchParams.get(LEGACY_RIVAL);
    const pilot = explicitPilot ?? (myPilot !== rival ? myPilot : null);

    const update = (changes: Record<string, string | null>) => {
        setSearchParams((previous) => {
            const next = new URLSearchParams(previous);

            next.delete(LEGACY_PILOT);
            next.delete(LEGACY_RIVAL);
            if (pilot && !next.has(PILOT)) next.set(PILOT, pilot);
            if (rival && !next.has(RIVAL)) next.set(RIVAL, rival);

            for (const [name, value] of Object.entries(changes)) {
                if (value) next.set(name, value);
                else next.delete(name);
            }

            return next;
        }, { replace: true });
    };

    return {
        cupId: findCup(searchParams.get(CUP) ?? undefined)?.id ?? defaultCup?.id,
        pilot,
        rival,
        range: findRange(searchParams.get(RANGE)) ?? DEFAULT_RANGE,
        setCup: (cupId) => update({ [CUP]: cupId }),
        setPilot: (name) => update({ [PILOT]: name, [RIVAL]: name === rival ? null : rival }),
        setRival: (name) => update({ [RIVAL]: name }),
        setRange: (option) => update({ [RANGE]: option.key }),
        swap: () => update({ [PILOT]: rival, [RIVAL]: pilot }),
    };
}

export function comparePilotsPath(pilot: string, rival: string): string {
    const query = new URLSearchParams({ [PILOT]: pilot, [RIVAL]: rival });
    return `/statistics/performance?${query}`;
}
