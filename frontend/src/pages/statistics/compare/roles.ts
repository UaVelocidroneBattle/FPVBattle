export type Role = 'reference' | 'rival';

interface RoleStyle {
    title: string;
    hint: string;
    /** For SVG fills and strokes. */
    color: string;
    text: string;
    border: string;
    background: string;
}

/**
 * What each side of the comparison is called and how it is drawn, everywhere on the page, so one
 * colour always means one pilot. Tailwind needs whole class names in the source, so they are
 * spelled out rather than built from the colour.
 */
export const roles: Record<Role, RoleStyle> = {
    reference: {
        title: 'Reference',
        hint: 'The baseline you measure against',
        color: 'rgb(52, 211, 153)',
        text: 'text-emerald-400',
        border: 'border-emerald-400',
        background: 'bg-emerald-400',
    },
    rival: {
        title: 'Rival',
        hint: 'Measured against the reference',
        color: 'rgb(251, 191, 36)',
        text: 'text-amber-400',
        border: 'border-amber-400',
        background: 'bg-amber-400',
    },
};
