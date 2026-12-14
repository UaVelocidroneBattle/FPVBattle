import { lazy, useEffect } from 'react';
import { ArrowLeftRight } from 'lucide-react';
import type { HeadToHeadModel } from '@/api/client';
import { ChartContainer } from '@/components/ChartContainer';
import SegmentedControl from '@/components/ui/SegmentedControl';
import { Spinner } from '@/components/ui/spinner';
import { Error } from '@/components/ui/error';
import { useCups } from '@/hooks/useCups';
import { LoadingStates } from '@/lib/loadingStates';
import { useHighlightedPilot } from '@/hooks/useHighlightedPilot';
import {
    HeadToHeadQuery,
    RivalsQuery,
    useComparablePilots,
    useComparisonStore,
    useHeadToHead,
    useSuggestedRivals,
} from '@/store/comparisonStore';
import { RangeOption, rangeOptions, widerRange } from './comparisonRanges';
import HeadToHeadScorecard from './HeadToHeadScorecard';
import PilotRoleCard from './PilotRoleCard';
import RaceLog from './RaceLog';
import SuggestedRivals from './SuggestedRivals';
import { useComparisonParams } from './useComparisonParams';

const GapChart = lazy(() => import('./GapChart'));

function ComparePilotsPage() {
    const { cups } = useCups();
    const myPilot = useHighlightedPilot();
    const { cupId, pilot, rival, range, setCup, setPilot, setRival, setRange, swap } = useComparisonParams();

    const headToHeadQuery: HeadToHeadQuery | null = cupId && pilot && rival ? { cupId, pilot, rival, range: range.range } : null;
    const rivalsQuery: RivalsQuery | null = cupId && pilot ? { cupId, pilot, range: range.range } : null;

    const pilots = useComparablePilots(cupId);
    const headToHead = useHeadToHead(headToHeadQuery);
    const rivals = useSuggestedRivals(rivalsQuery);

    useEffect(() => {
        if (cupId) useComparisonStore.getState().fetchPilots(cupId);
    }, [cupId]);

    useEffect(() => {
        if (cupId && pilot && rival) useComparisonStore.getState().fetchHeadToHead({ cupId, pilot, rival, range: range.range });
    }, [cupId, pilot, rival, range.range]);

    useEffect(() => {
        if (cupId && pilot) useComparisonStore.getState().fetchRivals({ cupId, pilot, range: range.range });
    }, [cupId, pilot, range.range]);

    if (!cupId) return <Spinner />;

    const comparison = headToHead.data;
    const rangeLabel = range.phrase;

    return (
        <div className="space-y-4">
            <h1 className="sr-only">Compare pilots</h1>

            <div className="flex flex-wrap items-center justify-between gap-3 pb-4">
                <p className="text-sm text-slate-300">
                    Pick a reference and a rival to see how they compare in every race they both flew.
                </p>
                <div className="flex flex-wrap items-center gap-2">
                    {cups.length > 1 && (
                        <SegmentedControl
                            ariaLabel="Class"
                            options={cups.map((cup) => ({ label: cup.name, value: cup.id }))}
                            value={cupId}
                            onChange={setCup}
                        />
                    )}
                    <SegmentedControl<RangeOption>
                        ariaLabel="Time frame"
                        options={rangeOptions.map((option) => ({ label: option.key, value: option }))}
                        value={range}
                        onChange={setRange}
                    />
                </div>
            </div>

            {pilots.state === 'Error' && <Error />}

            <div className="grid items-stretch gap-2 md:grid-cols-[1fr_auto_1fr]">
                <PilotRoleCard
                    role="reference"
                    pilots={pilots.data ?? []}
                    selected={pilot}
                    excluded={rival}
                    details={comparison?.reference ?? null}
                    rangeLabel={rangeLabel}
                    myPilot={myPilot}
                    onSelect={setPilot}
                />
                <div className="flex items-center justify-center gap-2 md:flex-col">
                    <span className="text-xs uppercase tracking-wide text-slate-500">vs</span>
                    <button
                        type="button"
                        onClick={swap}
                        disabled={!pilot || !rival}
                        title="Swap the reference and the rival"
                        aria-label="Swap the reference and the rival"
                        className="border border-slate-600 p-2 text-slate-300 transition-colors hover:border-emerald-400 hover:text-emerald-400 disabled:opacity-40"
                    >
                        <ArrowLeftRight className="h-4 w-4" />
                    </button>
                </div>
                <PilotRoleCard
                    role="rival"
                    pilots={pilots.data ?? []}
                    selected={rival}
                    excluded={pilot}
                    details={comparison?.rival ?? null}
                    rangeLabel={rangeLabel}
                    myPilot={myPilot}
                    onSelect={setRival}
                />
            </div>

            {pilot && rivals.data && (
                <SuggestedRivals pilot={pilot} rivals={rivals.data} selected={rival} onSelect={setRival} />
            )}

            {!pilot && (
                <Hint>
                    Start with the reference: usually yourself. Every number on this page is measured from the
                    reference, so a gap above zero means the reference was ahead.
                </Hint>
            )}

            {pilot && !rival && <Hint>Now pick a rival, or take one of the closest rivals above.</Hint>}

            {headToHeadQuery && (
                <HeadToHeadSection
                    state={headToHead.state}
                    status={headToHead.status}
                    comparison={comparison}
                    range={range}
                    onRangeChange={setRange}
                />
            )}
        </div>
    );
}

interface HeadToHeadSectionProps {
    state: LoadingStates;
    status?: number;
    comparison: HeadToHeadModel | null;
    range: RangeOption;
    onRangeChange: (range: RangeOption) => void;
}

function HeadToHeadSection({ state, status, comparison, range, onRangeChange }: HeadToHeadSectionProps) {
    if (state === 'Loading' || state === 'Idle') return <Spinner />;

    if (state === 'Error') {
        return status === 404
            ? <Hint>One of these pilots was not found. Pick them again from the lists above.</Hint>
            : <Error />;
    }

    if (!comparison) return null;

    if (comparison.races.length === 0) {
        const wider = widerRange(range);
        return (
            <Hint>
                {comparison.reference.name} and {comparison.rival.name} have no races together in {range.phrase}.
                {wider && (
                    <button type="button" onClick={() => onRangeChange(wider)} className="ml-1 text-emerald-400 hover:underline">
                        Look at {wider.phrase}
                    </button>
                )}
            </Hint>
        );
    }

    return (
        <>
            <HeadToHeadScorecard headToHead={comparison} />
            <section aria-label="Gap per race" className="bg-slate-800 p-4">
                <h2 className="mb-1 text-lg font-semibold text-white">Gap in each race</h2>
                <p className="mb-3 text-xs text-slate-400">
                    How much faster one pilot was, as a share of the reference's time. Bars stop at 25%; hover a bar for the real times.
                </p>
                <div className="overflow-x-auto sm:overflow-visible">
                    <div className="min-w-[560px] sm:min-w-0">
                        <ChartContainer className="bg-none" height="340px" overflowVisible>
                            <GapChart headToHead={comparison} />
                        </ChartContainer>
                    </div>
                </div>
            </section>
            <RaceLog key={`${comparison.reference.name}|${comparison.rival.name}|${range.key}`} headToHead={comparison} />
        </>
    );
}

function Hint({ children }: { children: React.ReactNode }) {
    return <div className="bg-slate-800 p-6 text-center text-sm text-slate-400">{children}</div>;
}

export default ComparePilotsPage;
