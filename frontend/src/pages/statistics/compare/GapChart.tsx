import { BarCustomLayerProps, BarDatum, ResponsiveBar } from '@nivo/bar';
import type { HeadToHeadModel, SharedRaceModel } from '@/api/client';
import { chartTheme } from '@/lib/chartTheme';
import { formatDate } from '@/lib/utils';
import { formatDayAndMonth, formatGap, formatTime } from './formatting';
import { roles } from './roles';

/** Bars stop here, so one crash day doesn't flatten every other race; the tooltip keeps the real gap. */
const CLIP_PERCENT = 25;
const TREND_COLOR = 'rgb(226, 232, 240)';
const TIE_COLOR = 'rgb(100, 116, 139)';
const X_TICKS = 8;

interface GapBar extends BarDatum {
    race: string;
    gap: number;
    trend: number;
    clipped: number;
}

interface GapChartProps {
    headToHead: HeadToHeadModel;
}

const clip = (percent: number) => Math.max(-CLIP_PERCENT, Math.min(CLIP_PERCENT, percent));

/**
 * One bar per race both pilots flew: up when the reference was ahead, down when the rival was.
 * Percent rather than seconds, so a 30 s track and a 300 s track weigh the same. The line is
 * the median of the last races, which shows who is pulling away without one crash moving it.
 */
export default function GapChart({ headToHead }: GapChartProps) {
    const races = headToHead.races;
    const bars: GapBar[] = races.map((race, index) => {
        const gap = Number(race.gapPercent);
        return {
            race: String(index),
            gap: clip(gap),
            trend: clip(Number(race.trendGapPercent)),
            clipped: Math.abs(gap) > CLIP_PERCENT ? 1 : 0,
        };
    });

    const extent = Math.max(1, Math.ceil(Math.max(...bars.map((bar) => Math.abs(bar.gap)))));
    const tickStep = Math.max(1, Math.ceil(races.length / X_TICKS));

    return (
        <div className="flex h-full flex-col">
            <div className={`text-xs ${roles.reference.text}`}>▲ {headToHead.reference.name} ahead</div>
            <div className="min-h-0 flex-1">
                <ResponsiveBar<GapBar>
                    data={bars}
                    keys={['gap']}
                    indexBy="race"
                    valueScale={{ type: 'linear', min: -extent, max: extent }}
                    theme={chartTheme}
                    margin={{ top: 10, right: 16, bottom: 30, left: 48 }}
                    padding={0.2}
                    colors={({ data }) => colorOf(races[Number(data.race)])}
                    enableLabel={false}
                    enableGridX={false}
                    axisLeft={{ tickValues: 5, format: (value) => `${Math.abs(Number(value))}%` }}
                    axisBottom={{
                        tickSize: 0,
                        tickPadding: 8,
                        tickValues: bars.filter((_, index) => index % tickStep === 0).map((bar) => bar.race),
                        format: (index) => dayLabelOf(races[Number(index)]),
                    }}
                    markers={[{ axis: 'y', value: 0, lineStyle: { stroke: 'rgba(203, 213, 225, 0.5)', strokeWidth: 1 } }]}
                    layers={['grid', 'axes', 'bars', 'markers', ClipMarks, TrendLine]}
                    tooltip={({ data }) => <GapTooltip race={races[Number(data.race)]} headToHead={headToHead} />}
                    role="img"
                    ariaLabel={`Gap between ${headToHead.reference.name} and ${headToHead.rival.name} in each race`}
                />
            </div>
            <div className="flex items-center justify-between text-xs">
                <span className={roles.rival.text}>▼ {headToHead.rival.name} ahead</span>
                <span className="flex items-center gap-2 text-slate-400">
                    <span className="inline-block h-0.5 w-5" style={{ background: TREND_COLOR }} />
                    Trend: median of the last 10 races
                </span>
            </div>
        </div>
    );
}

// The axis animates ticks of the previous selection out, so it can ask for a race the new one doesn't have.
function dayLabelOf(race: SharedRaceModel | undefined): string {
    return race ? formatDayAndMonth(race.date) : '';
}

function colorOf(race: SharedRaceModel): string {
    if (race.outcome === 'ReferenceAhead') return roles.reference.color;
    if (race.outcome === 'RivalAhead') return roles.rival.color;
    return TIE_COLOR;
}

function TrendLine({ bars, yScale }: BarCustomLayerProps<GapBar>) {
    if (bars.length < 2) return null;

    const path = bars
        .map((bar, index) => `${index === 0 ? 'M' : 'L'}${bar.x + bar.width / 2},${yScale(bar.data.data.trend)}`)
        .join(' ');

    return <path d={path} fill="none" stroke={TREND_COLOR} strokeWidth={2} strokeLinejoin="round" pointerEvents="none" />;
}

/** A notch at the end of each bar that was cut short. */
function ClipMarks({ bars, yScale }: BarCustomLayerProps<GapBar>) {
    return (
        <g pointerEvents="none">
            {bars.filter((bar) => bar.data.data.clipped).map((bar) => {
                const up = bar.data.data.gap > 0;
                const tip = yScale(up ? CLIP_PERCENT : -CLIP_PERCENT) as number;
                const centre = bar.x + bar.width / 2;
                const size = Math.max(3, Math.min(6, bar.width));
                const base = up ? tip + size : tip - size;

                return (
                    <path
                        key={bar.key}
                        d={`M${centre - size},${base} L${centre},${tip} L${centre + size},${base} Z`}
                        fill="rgb(15, 23, 42)"
                        stroke={TREND_COLOR}
                        strokeWidth={1}
                    />
                );
            })}
        </g>
    );
}

function GapTooltip({ race, headToHead }: { race: SharedRaceModel; headToHead: HeadToHeadModel }) {
    const gap = Number(race.gapPercent);
    const seconds = Math.abs(race.rivalTime - race.referenceTime);
    const leader = race.outcome === 'ReferenceAhead' ? headToHead.reference.name : headToHead.rival.name;

    return (
        <div className="whitespace-nowrap border border-slate-700 bg-slate-900 px-3 py-2 text-sm text-slate-200 shadow-lg">
            <div className="text-xs text-slate-400">{formatDate(race.date)}</div>
            <div className="mb-2 font-semibold">{race.sceneName} - {race.trackName}</div>
            <TooltipRow name={headToHead.reference.name} className={roles.reference.text} time={race.referenceTime} />
            <TooltipRow name={headToHead.rival.name} className={roles.rival.text} time={race.rivalTime} />
            <div className="mt-2 border-t border-slate-700 pt-2">
                {race.outcome === 'Tie'
                    ? 'Tie'
                    : `${leader} ahead by ${formatTime(seconds)} (${formatGap(gap)})`}
            </div>
        </div>
    );
}

function TooltipRow({ name, className, time }: { name: string; className: string; time: number }) {
    return (
        <div className="flex justify-between gap-4">
            <span className={className}>{name}</span>
            <span className="tabular-nums">{formatTime(time)}</span>
        </div>
    );
}
