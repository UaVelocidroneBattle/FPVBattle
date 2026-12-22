import { Suspense, lazy } from "react";
import type { SupportChatRefusal } from "@/api/client";
import type { ChatExchange } from "@/store/supportChatStore";

// The question is already spent, so an answer that can't be formatted (offline, or a new deploy) still shows as plain text.
const AnswerMarkdown = lazy(() => import("./AnswerMarkdown").catch(() => ({ default: PlainAnswer })));

function PlainAnswer({ text }: { text: string }) {
    return <p className="whitespace-pre-wrap break-words">{text}</p>;
}

const REFUSAL_MESSAGES: Record<SupportChatRefusal, string> = {
    Disabled: "The support chat is switched off at the moment.",
    InvalidQuestion: "This question is empty or too long. Try a shorter one.",
    DailyLimitReached: "You've used all your questions for today. You get new ones after 00:00 UTC.",
    BudgetSpent: "The support chat has reached its limit for this month. Ask in our Telegram or Discord instead.",
    ConversationNotFound: "This conversation is no longer available. Start a new one and ask again.",
    ConversationFull: "This conversation has reached its limit. Start a new one and ask again.",
    NoAnswer: "No answer came back. Please try again.",
};

function ChatExchangeView({ exchange: { question, answer, refusal } }: { exchange: ChatExchange }) {
    return (
        <div className="space-y-3">
            <p className="ml-auto w-fit max-w-[85%] whitespace-pre-wrap break-words bg-emerald-500/10 px-4 py-2 text-slate-200">
                {question}
            </p>
            <div className="border border-slate-700 bg-slate-800/50 px-4 py-3">
                {answer !== null ? (
                    <Suspense fallback={<PlainAnswer text={answer} />}>
                        <AnswerMarkdown text={answer} />
                    </Suspense>
                ) : refusal !== null ? (
                    <p className="text-amber-400">{REFUSAL_MESSAGES[refusal]}</p>
                ) : (
                    <p className="animate-pulse text-slate-400">Looking into it…</p>
                )}
            </div>
        </div>
    );
}

export default ChatExchangeView;
