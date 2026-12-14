import { useState } from 'react';
import type { HeadToHeadModel, SharedRaceModel } from '@/api/client';
import { formatDate, cn } from '@/lib/utils';
import { formatGap, formatTime } from './formatting';
import { roles } from './roles';

const PAGE_SIZE = 20;

interface RaceLogProps {
    headToHead: HeadToHeadModel;
}

function RaceLog({ headToHead }: RaceLogProps) {
    const [page, setPage] = useState(0);
    const races = [...headToHead.races].reverse();
    const pages = Math.ceil(races.length / PAGE_SIZE);
    const visible = races.slice(page * PAGE_SIZE, (page + 1) * PAGE_SIZE);

    return (
        <section aria-label="Race log" className="bg-slate-800 p-4">
            <h2 className="mb-3 text-lg font-semibold text-white">Races together</h2>
            <div className="overflow-x-auto">
                <table className="w-full min-w-[520px] text-sm">
                    <thead>
                        <tr className="border-b border-slate-700 text-left text-xs text-slate-400">
                            <th className="py-2 pr-3 font-normal">Date</th>
                            <th className="py-2 pr-3 font-normal">Track</th>
                            <th className={cn('py-2 pr-3 text-right font-normal', roles.reference.text)}>{headToHead.reference.name}</th>
                            <th className={cn('py-2 pr-3 text-right font-normal', roles.rival.text)}>{headToHead.rival.name}</th>
                            <th className="py-2 text-right font-normal">Gap</th>
                        </tr>
                    </thead>
                    <tbody>
                        {visible.map((race) => <RaceRow key={`${race.date}|${race.trackName}`} race={race} />)}
                    </tbody>
                </table>
            </div>
            {pages > 1 && (
                <div className="mt-3 flex items-center justify-end gap-3 text-xs text-slate-400">
                    <button type="button" disabled={page === 0} onClick={() => setPage(page - 1)} className="hover:text-emerald-400 disabled:opacity-40">
                        Newer
                    </button>
                    <span>Page {page + 1} of {pages}</span>
                    <button type="button" disabled={page === pages - 1} onClick={() => setPage(page + 1)} className="hover:text-emerald-400 disabled:opacity-40">
                        Older
                    </button>
                </div>
            )}
        </section>
    );
}

function RaceRow({ race }: { race: SharedRaceModel }) {
    const leader = race.outcome === 'ReferenceAhead' ? roles.reference : race.outcome === 'RivalAhead' ? roles.rival : null;

    return (
        <tr className="border-b border-slate-700/50 text-slate-300">
            <td className="py-2 pr-3 whitespace-nowrap text-slate-400">{formatDate(race.date)}</td>
            <td className="py-2 pr-3">
                <span className="hidden text-slate-400 sm:inline">{race.sceneName} - </span>{race.trackName}
            </td>
            <TimeCell time={race.referenceTime} faster={race.outcome === 'ReferenceAhead'} className={roles.reference.text} />
            <TimeCell time={race.rivalTime} faster={race.outcome === 'RivalAhead'} className={roles.rival.text} />
            <td className={cn('py-2 text-right tabular-nums whitespace-nowrap', leader?.text)}>
                {leader ? formatGap(Number(race.gapPercent)) : 'Tie'}
            </td>
        </tr>
    );
}

function TimeCell({ time, faster, className }: { time: number; faster: boolean; className: string }) {
    return (
        <td className="py-2 pr-3 text-right tabular-nums whitespace-nowrap">
            <span className={cn(faster && cn('font-semibold', className))}>{formatTime(time)}</span>
        </td>
    );
}

export default RaceLog;
