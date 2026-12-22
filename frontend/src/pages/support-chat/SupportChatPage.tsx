import { useEffect, useRef } from "react";
import { Spinner } from "@/components/ui/spinner";
import { compactSecondaryButtonClass } from "@/lib/formStyles";
import { useAuthStore } from "@/store/authStore";
import { useSupportChatStore } from "@/store/supportChatStore";
import ChatExchangeView from "./ChatExchangeView";
import QuestionForm from "./QuestionForm";

const EXAMPLE_QUESTIONS = [
    "Why doesn't my time show up?",
    "How did I do in the last race?",
    "How do I get a freezie?",
];

function SupportChatPage() {
    const user = useAuthStore((state) => state.user);
    const authState = useAuthStore((state) => state.state);
    const status = useSupportChatStore((state) => state.status);

    if (authState === "Loading") return <Spinner />;
    if (status && !status.enabled) return <Notice>The support chat is switched off at the moment.</Notice>;
    if (!user) return <Notice>Sign in to use the support chat.</Notice>;
    return <Conversation />;
}

function Notice({ children }: { children: string }) {
    return <p className="mt-8 text-center text-slate-400">{children}</p>;
}

function Conversation() {
    const exchanges = useSupportChatStore((state) => state.exchanges);
    const isAnswering = useSupportChatStore((state) => state.askState === "Loading");
    const { ask, startNewConversation } = useSupportChatStore.getState();
    const lastExchangeRef = useRef<HTMLLIElement>(null);

    useEffect(() => {
        lastExchangeRef.current?.scrollIntoView({ behavior: "smooth", block: "start" });
    }, [exchanges]);

    return (
        <div className="mx-auto flex w-full max-w-2xl flex-1 flex-col">
            <div className="mb-6 flex min-h-12 items-center justify-between gap-4 border-b border-slate-700 pb-4">
                <h1 className="text-2xl font-bold text-white">Support chat</h1>
                {exchanges.length > 0 && (
                    <button onClick={startNewConversation} disabled={isAnswering} className={compactSecondaryButtonClass}>
                        New conversation
                    </button>
                )}
            </div>

            <div className="flex-1">
                {exchanges.length === 0 ? (
                    <Introduction onPick={ask} />
                ) : (
                    <ul className="space-y-6 pb-6" aria-live="polite">
                        {exchanges.map((exchange, i) => (
                            <li key={exchange.id} ref={i === exchanges.length - 1 ? lastExchangeRef : null} className="scroll-mt-4">
                                <ChatExchangeView exchange={exchange} />
                            </li>
                        ))}
                    </ul>
                )}
            </div>

            <QuestionForm onAsk={ask} isAnswering={isAnswering} />
        </div>
    );
}

function Introduction({ onPick }: { onPick: (question: string) => void }) {
    return (
        <div className="space-y-4 text-slate-300">
            <p>
                Ask how FPV Battle works or about your own results, in any language. An AI assistant answers,
                so it can be wrong. It can look things up but can't change anything.
            </p>
            <p className="text-sm text-slate-400">
                Questions and answers are stored, and the FPV Battle admins can read them.
            </p>
            <div className="flex flex-wrap gap-2">
                {EXAMPLE_QUESTIONS.map((question) => (
                    <button key={question} onClick={() => onPick(question)} className={compactSecondaryButtonClass}>
                        {question}
                    </button>
                ))}
            </div>
        </div>
    );
}

export default SupportChatPage;
