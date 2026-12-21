namespace FpvBattle.Application.Features.SupportChat.KnowledgeBase;

public static class SupportChatKnowledgeBase
{
    private const string ResourceName = "SupportChat.KnowledgeBase.md";

    private static readonly Lazy<string> LazyText = new(Load);

    public static string Text => LazyText.Value;

    private static string Load()
    {
        using var stream = typeof(SupportChatKnowledgeBase).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' is missing");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
