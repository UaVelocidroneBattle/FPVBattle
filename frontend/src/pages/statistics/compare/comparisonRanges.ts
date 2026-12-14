import type { ComparisonRange } from '@/api/client';

export type RangeKey = '1M' | '6M' | '1Y' | 'All';

export interface RangeOption {
    key: RangeKey;
    range: ComparisonRange;
    /** Completes "in the last …" style sentences, e.g. "No shared races in the last month". */
    phrase: string;
}

export const rangeOptions: readonly RangeOption[] = [
    { key: '1M', range: 'Month', phrase: 'the last month' },
    { key: '6M', range: 'HalfYear', phrase: 'the last 6 months' },
    { key: '1Y', range: 'Year', phrase: 'the last year' },
    { key: 'All', range: 'All', phrase: 'all time' },
];

export const DEFAULT_RANGE: RangeOption = rangeOptions[1];

export const findRange = (key: string | null): RangeOption | undefined =>
    rangeOptions.find((option) => option.key === key);

export const widerRange = (option: RangeOption): RangeOption | undefined =>
    rangeOptions[rangeOptions.indexOf(option) + 1];
