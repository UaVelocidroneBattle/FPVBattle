import { Link } from 'react-router-dom';
import { ArrowLeftRight } from 'lucide-react';
import { useHighlightedPilot } from '@/hooks/useHighlightedPilot';
import { comparePilotsPath } from '../compare/useComparisonParams';

interface CompareWithMeLinkProps {
    pilot: string;
}

/** Opens the compare page with the signed-in user's pilot as the reference and this one as the rival. */
function CompareWithMeLink({ pilot }: CompareWithMeLinkProps) {
    const myPilot = useHighlightedPilot();

    if (!myPilot || myPilot === pilot) return null;

    return (
        <>
            <span aria-hidden="true" className="text-slate-600">·</span>
            <Link to={comparePilotsPath(myPilot, pilot)} className="flex items-center gap-1.5 text-emerald-400 hover:underline">
                <ArrowLeftRight className="h-3.5 w-3.5" />
                Compare with me
            </Link>
        </>
    );
}

export default CompareWithMeLink;
