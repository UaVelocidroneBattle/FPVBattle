namespace FpvBattle.Application.Features.SupportChat;

public interface ISupportChatModelClient
{
    // A failed, refused or timed-out call returns a reply without an answer, so the usage spent until then isn't lost.
    Task<SupportChatModelReply> ReplyAsync(SupportChatModelRequest request, CancellationToken ct);
}

public sealed record SupportChatModelRequest(
    string Model,
    int MaxOutputTokens,
    int MaxToolCalls,
    string CachedInstructions,
    string Context,
    IReadOnlyList<SupportChatExchange> History,
    string Question,
    ISupportChatToolbox Toolbox);

public sealed record SupportChatExchange(string Question, string Answer);

public sealed record SupportChatModelReply(string? Answer, SupportChatUsage Usage, IReadOnlyList<string> ToolCalls);
