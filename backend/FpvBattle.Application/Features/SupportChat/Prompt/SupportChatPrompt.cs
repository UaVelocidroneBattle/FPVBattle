namespace FpvBattle.Application.Features.SupportChat.Prompt;

public static class SupportChatPrompt
{
    private static readonly Lazy<string> LazyKnowledgeBase = new(() => Read("knowledge-base.md"));
    private static readonly Lazy<string> LazyInstructions = new(() => $"{Read("instructions.md")}\n{KnowledgeBase}");

    public static string KnowledgeBase => LazyKnowledgeBase.Value;

    public static string Instructions => LazyInstructions.Value;

    private static string Read(string fileName)
    {
        var resourceName = $"SupportChat.Prompt.{fileName}";

        using var stream = typeof(SupportChatPrompt).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' is missing");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
