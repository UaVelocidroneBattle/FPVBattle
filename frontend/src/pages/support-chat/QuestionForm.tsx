import { type FormEvent, type KeyboardEvent, useState } from "react";
import { compactPrimaryButtonClass } from "@/lib/formStyles";
import { useSupportChatStore } from "@/store/supportChatStore";

interface QuestionFormProps {
    onAsk: (question: string) => void;
    isAnswering: boolean;
}

function QuestionForm({ onAsk, isAnswering }: QuestionFormProps) {
    const [question, setQuestion] = useState("");
    const status = useSupportChatStore((state) => state.status);
    const canAsk = !isAnswering && question.trim() !== "";

    const submit = (event: FormEvent) => {
        event.preventDefault();
        if (!canAsk) return;

        onAsk(question.trim());
        setQuestion("");
    };

    const submitOnEnter = (event: KeyboardEvent<HTMLTextAreaElement>) => {
        const isPickingCharacter = event.nativeEvent.isComposing;
        if (event.key === "Enter" && !event.shiftKey && !isPickingCharacter) submit(event);
    };

    return (
        <form
            onSubmit={submit}
            className="sticky bottom-0 border border-slate-600 bg-slate-900 transition-colors focus-within:border-emerald-400"
        >
            <textarea
                value={question}
                onChange={(event) => setQuestion(event.target.value)}
                onKeyDown={submitOnEnter}
                maxLength={status?.maxQuestionLength}
                rows={2}
                aria-label="Your question"
                placeholder="Your question…"
                className="block w-full resize-none bg-transparent px-4 pt-3 placeholder:text-slate-500 focus:outline-none"
            />
            <div className="flex items-center justify-between gap-4 py-2 pl-4 pr-2">
                <p className="text-xs text-slate-400">
                    {status && `Questions left today: ${status.questionsLeftToday}`}
                </p>
                <button type="submit" disabled={!canAsk} className={compactPrimaryButtonClass}>Ask</button>
            </div>
        </form>
    );
}

export default QuestionForm;
