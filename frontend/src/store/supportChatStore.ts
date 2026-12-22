import { create } from "zustand";
import { getApiSupportChatStatus, postApiSupportChatAsk } from "@/api/client";
import type { SupportChatAnswerModel, SupportChatRefusal, SupportChatStatusModel } from "@/api/client";
import { LoadingStates } from "@/lib/loadingStates";

export interface ChatExchange {
    id: number;
    question: string;
    answer: string | null;
    /** Why there is no answer; null while the answer is being written. */
    refusal: SupportChatRefusal | null;
}

interface SupportChatState {
    status: SupportChatStatusModel | null;
    /** The user the latest status request was made for; null for a visitor. */
    statusUserId: string | null | undefined;
    conversationId: string | null;
    exchanges: ChatExchange[];
    askState: LoadingStates;
}

interface SupportChatActions {
    /** Loads the status for the given user. Another user starts with an empty conversation. */
    fetchStatus: (userId: string | null) => Promise<void>;
    ask: (question: string) => Promise<void>;
    startNewConversation: () => void;
}

type SupportChatStore = SupportChatState & SupportChatActions;

let nextExchangeId = 1;

const emptyConversation: Pick<SupportChatState, "conversationId" | "exchanges" | "askState"> = {
    conversationId: null,
    exchanges: [],
    askState: "Idle",
};

/** The outcome of a question, or null when the server never got to it (network, expired session, rate limit). */
async function sendQuestion(question: string, conversationId: string | null): Promise<SupportChatAnswerModel | null> {
    try {
        const response = await postApiSupportChatAsk({ body: { question, conversationId } });
        const outcome = response.data ?? response.error;
        return outcome?.answer || outcome?.refusal ? outcome : null;
    } catch {
        return null;
    }
}

export const useSupportChatStore = create<SupportChatStore>()((set, get) => ({
    status: null,
    statusUserId: undefined,
    ...emptyConversation,

    fetchStatus: async (userId) => {
        if (get().statusUserId !== userId) set({ statusUserId: userId, ...emptyConversation });

        try {
            const response = await getApiSupportChatStatus();
            if (response.data && get().statusUserId === userId) set({ status: response.data });
        } catch {
            // The links to the chat stay as they are; the next page load tries again
        }
    },

    ask: async (question) => {
        if (get().askState === "Loading") return;

        const id = nextExchangeId++;
        set((state) => ({
            exchanges: [...state.exchanges, { id, question, answer: null, refusal: null }],
            askState: "Loading",
        }));

        const outcome = await sendQuestion(question, get().conversationId);

        // The user signed out or started a new conversation while the answer was being written
        if (!get().exchanges.some((exchange) => exchange.id === id)) return;

        set((state) => ({
            exchanges: state.exchanges.map((exchange) => exchange.id === id
                ? { ...exchange, answer: outcome?.answer ?? null, refusal: outcome ? outcome.refusal ?? null : "NoAnswer" }
                : exchange),
            conversationId: outcome?.conversationId ?? state.conversationId,
            status: state.status && outcome
                ? { ...state.status, questionsLeftToday: outcome.questionsLeftToday }
                : state.status,
            askState: outcome?.answer ? "Loaded" : "Error",
        }));
    },

    startNewConversation: () => set(emptyConversation),
}));
