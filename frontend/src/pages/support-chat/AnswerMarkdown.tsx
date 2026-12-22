import Markdown, { type Components } from "react-markdown";
import remarkGfm from "remark-gfm";

const components: Components = {
    a: ({ href, children }) => (
        <a href={href} target="_blank" rel="noopener noreferrer" className="text-emerald-400 transition-colors hover:text-emerald-300">
            {children}
        </a>
    ),
    ul: ({ children }) => <ul className="list-outside list-disc space-y-1 pl-6">{children}</ul>,
    ol: ({ children }) => <ol className="list-outside list-decimal space-y-1 pl-6">{children}</ol>,
};

/** Images are left out: an answer can quote names other people chose, and an image would load from any address in them. */
function AnswerMarkdown({ text }: { text: string }) {
    return (
        <div className="space-y-3 break-words">
            <Markdown remarkPlugins={[remarkGfm]} disallowedElements={["img"]} components={components}>
                {text}
            </Markdown>
        </div>
    );
}

export default AnswerMarkdown;
