import { Fragment } from 'react';
import type { ComparablePilotModel, ComparedPilotModel } from '@/api/client';
import ComboBox from '@/components/ComboBox';
import CountryFlag from '@/components/ui/CountryFlag';
import PilotName from '@/components/PilotName';
import { countryName } from '@/lib/countries';
import { cn } from '@/lib/utils';
import Dot from './Dot';
import { Role, roles } from './roles';

interface PilotRoleCardProps {
    role: Role;
    pilots: ComparablePilotModel[];
    selected: string | null;
    /** The pilot picked on the other side, who can't be picked here as well. */
    excluded: string | null;
    /** Facts about the selected pilot, once the comparison has loaded. */
    details: ComparedPilotModel | null;
    rangeLabel: string;
    myPilot: string | null;
    onSelect: (pilot: string) => void;
}

function PilotRoleCard({ role, pilots, selected, excluded, details, rangeLabel, myPilot, onSelect }: PilotRoleCardProps) {
    const style = roles[role];
    const choices = pilots.filter((pilot) => pilot.name !== excluded);
    const value = pilots.find((pilot) => pilot.name === selected) ?? (selected ? { name: selected, country: null } : null);
    const canUseMe = myPilot !== null && myPilot !== selected && myPilot !== excluded;

    return (
        <section aria-label={style.title} className={cn('flex flex-col gap-3 border-t-2 bg-slate-800 p-4', style.border)}>
            <div className="flex items-baseline justify-between gap-2">
                <div>
                    <h2 className="flex items-center gap-2 text-sm font-semibold">
                        <span className={cn('uppercase tracking-wide', style.text)}>{style.title}</span>
                        {selected !== null && selected === myPilot && (
                            <>
                                <Dot />
                                <span className="text-slate-400">you</span>
                            </>
                        )}
                    </h2>
                    <p className="text-xs text-slate-400">{style.hint}</p>
                </div>
                {canUseMe && myPilot && (
                    <button type="button" onClick={() => onSelect(myPilot)} className="text-xs text-slate-400 hover:text-emerald-400">
                        Use me
                    </button>
                )}
            </div>

            <ComboBox
                defaultCaption={role === 'reference' ? 'Pick the reference' : 'Pick a rival'}
                items={choices}
                getKey={(pilot) => pilot.name}
                getLabel={(pilot) => pilot.name}
                renderLabel={(pilot) => (
                    <span className="flex items-center gap-2 truncate">
                        {pilot.country && <CountryFlag countryCode={pilot.country} className="text-xs" />}
                        {pilot.name}
                    </span>
                )}
                onSelect={(pilot) => onSelect(pilot.name)}
                value={value}
                triggerClassName="w-full"
            />

            {details && <PilotFacts details={details} rangeLabel={rangeLabel} />}
        </section>
    );
}

function PilotFacts({ details, rangeLabel }: { details: ComparedPilotModel; rangeLabel: string }) {
    const facts = [
        <PilotName key="name" name={details.name} className="text-slate-200" />,
        details.country ? (
            <span key="country" className="flex items-center gap-1.5">
                <CountryFlag countryCode={details.country} />
                {countryName(details.country)}
            </span>
        ) : null,
        details.league ? <span key="league">{details.league} league</span> : null,
        details.paceRank ? <span key="pace">Pace rating #{details.paceRank}</span> : null,
        <span key="races">{details.racesFlown} {details.racesFlown === 1 ? 'race' : 'races'} in {rangeLabel}</span>,
    ].filter((fact): fact is JSX.Element => fact !== null);

    return (
        <div className="flex flex-wrap items-center gap-x-2 gap-y-1 text-xs text-slate-400">
            {facts.map((fact, index) => (
                <Fragment key={fact.key ?? index}>
                    {index > 0 && <Dot />}
                    {fact}
                </Fragment>
            ))}
        </div>
    );
}

export default PilotRoleCard;
