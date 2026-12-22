namespace FpvBattle.Application.Features.SupportChat;

public sealed record SupportChatUsage(long InputTokens, long OutputTokens, long CacheReadTokens, long CacheWriteTokens)
{
    public static readonly SupportChatUsage None = new(0, 0, 0, 0);

    public static SupportChatUsage operator +(SupportChatUsage a, SupportChatUsage b) => new(
        a.InputTokens + b.InputTokens,
        a.OutputTokens + b.OutputTokens,
        a.CacheReadTokens + b.CacheReadTokens,
        a.CacheWriteTokens + b.CacheWriteTokens);
}
