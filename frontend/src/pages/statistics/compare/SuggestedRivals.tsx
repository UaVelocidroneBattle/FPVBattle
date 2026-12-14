import type { SuggestedRivalModel } from '@/api/client';
import CountryFlag from '@/components/ui/CountryFlag';
import { cn } from '@/lib/utils';
import { formatGap } from './formatting';
import { roles } from './roles';

interface SuggestedRivalsProps {
    pilot: string;
    rivals: SuggestedRivalModel[];
    selected: string | null;
    onSelect: (rival: string) => void;
}

function SuggestedRivals({ pilot, rivals, selected, onSelect }: SuggestedRivalsProps) {
    if (rivals.length === 0) return null;

    return (
        <div className="flex flex-wrap items-center gap-2 text-sm">
            <span className="text-slate-400">Closest rivals of {pilot}:</span>
            {rivals.map((rival) => (
                <button
                    key={rival.name}
                    type="button"
                    onClick={() => onSelect(rival.name)}
                    aria-pressed={rival.name === selected}
                    title={describe(pilot, rival)}
                    className={cn(
                        'flex items-center gap-1.5 border px-2.5 py-1 text-xs transition-colors',
                        rival.name === selected
                            ? cn(roles.rival.border, roles.rival.text)
                            : 'border-slate-600 text-slate-300 hover:border-amber-400 hover:text-amber-400',
                    )}
                >
                    {rival.country && <CountryFlag countryCode={rival.country} />}
                    {rival.name}
                </button>
            ))}
        </div>
    );
}

function describe(pilot: string, rival: SuggestedRivalModel): string {
    const gap = Number(rival.medianGapPercent);
    const leader = gap >= 0 ? pilot : rival.name;
    return `${rival.sharedRaces} races together; ${leader} ahead by ${formatGap(gap)} in a typical race`;
}

export default SuggestedRivals;
