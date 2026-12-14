import { formatDate } from '@/lib/utils';

/** 52340 → '52.34 s' */
export const formatTime = (milliseconds: number) => `${(milliseconds / 1000).toFixed(2)} s`;

/** 1.234 → '1.23%', always without a sign: the words around it say who was ahead. */
export const formatGap = (percent: number) => `${Math.abs(percent).toFixed(2)}%`;

/** '2026-09-20T09:00:00' → '20.09' */
export const formatDayAndMonth = (date: string) => formatDate(date).slice(0, 5);
