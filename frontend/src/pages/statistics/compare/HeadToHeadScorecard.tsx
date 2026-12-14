import type { HeadToHeadModel, RaceOutcome } from '@/api/client';
import { cn } from '@/lib/utils';
import { formatGap } from './formatting';
import { Role, roles } from './roles';

interface HeadToHeadScorecardProps {
    headToHead: HeadToHeadModel;
}

/** Gaps this small are too close to call, whoever is technically ahead. */
const EVEN_GAP_PERCENT = 0.05;

function HeadToHeadScorecard({ headToHead }: HeadToHeadScorecardProps) {
    const { reference, rival, referenceWins, rivalWins, ties } = headToHead;
    const decided = referenceWins + rivalWins;
    const referenceShare = decided === 0 ? 50 : (referenceWins / decided) * 100;
    const nameOf = (outcome: RaceOutcome) => (outcome === 'ReferenceAhead' ? reference.name : rival.name);

    return (
        <section aria-label="Head-to-head summary" className="grid gap-px bg-slate-700 sm:grid-cols-2">
            <div className="bg-slate-800 p-4 sm:col-span-2">
                <div className="flex items-baseline justify-between text-2xl font-bold sm:text-3xl">
                    <span className={roles.reference.text}>{referenceWins}</span>
                    <span className="text-sm font-normal text-slate-400">
                        races won of {headToHead.races.length}{ties > 0 && `, ${ties} tied`}
                    </span>
                    <span className={roles.rival.text}>{rivalWins}</span>
                </div>
                <div className="mt-2 flex h-2 overflow-hidden" role="img" aria-label={`${reference.name} won ${Math.round(referenceShare)}% of decided races`}>
                    <div className={roles.reference.background} style={{ width: `${referenceShare}%` }} />
                    <div className={cn('flex-1', roles.rival.background)} />
                </div>
                <div className="mt-1 flex justify-between text-xs text-slate-400">
                    <span>{reference.name} · {Math.round(referenceShare)}%</span>
                    <span>{Math.round(100 - referenceShare)}% · {rival.name}</span>
                </div>
            </div>

            <Stat label="Typical gap">
                <TypicalGap headToHead={headToHead} />
            </Stat>

            <Stat label={`Who was ahead in the last ${headToHead.form.length} races`}>
                <div className="flex items-center gap-2">
                    <span className="text-xs font-normal text-slate-500">older</span>
                    <div className="flex flex-wrap items-center gap-1">
                        {headToHead.form.map((outcome, index) => (
                            <FormDot key={index} outcome={outcome} title={outcome === 'Tie' ? 'Tie' : `${nameOf(outcome)} ahead`} />
                        ))}
                    </div>
                    <span className="text-xs font-normal text-slate-500">newer</span>
                </div>
                {headToHead.streak && headToHead.streak.length > 1 && (
                    <div className="mt-1 text-xs font-normal text-slate-400">
                        {nameOf(headToHead.streak.holder)} won the last {headToHead.streak.length}
                    </div>
                )}
            </Stat>
        </section>
    );
}

function Stat({ label, children }: { label: string; children: React.ReactNode }) {
    return (
        <div className="bg-slate-800 p-4">
            <div className="text-xs text-slate-400">{label}</div>
            <div className="mt-1 text-lg font-semibold text-slate-200">{children}</div>
        </div>
    );
}

function TypicalGap({ headToHead }: HeadToHeadScorecardProps) {
    const gap = Number(headToHead.medianGapPercent);

    if (Math.abs(gap) < EVEN_GAP_PERCENT) return <span>Dead even</span>;

    const role: Role = gap > 0 ? 'reference' : 'rival';
    const leader = headToHead[role].name;

    return (
        <span>
            <span className={roles[role].text}>{leader}</span> by {formatGap(gap)}
        </span>
    );
}

function FormDot({ outcome, title }: { outcome: RaceOutcome; title: string }) {
    const colour = outcome === 'ReferenceAhead'
        ? roles.reference.background
        : outcome === 'RivalAhead' ? roles.rival.background : 'bg-slate-500';

    return <span title={title} className={cn('inline-block h-3 w-3 rounded-full', colour)} />;
}

export default HeadToHeadScorecard;
