namespace FpvBattle.Application.Features.SupportChat;

public sealed record SupportChatModel(
    string Id,
    decimal InputUsdPerMillion,
    decimal OutputUsdPerMillion,
    decimal CacheReadUsdPerMillion,
    decimal CacheWriteUsdPerMillion)
{
    public decimal CostOf(SupportChatUsage usage) =>
        (usage.InputTokens * InputUsdPerMillion
         + usage.OutputTokens * OutputUsdPerMillion
         + usage.CacheReadTokens * CacheReadUsdPerMillion
         + usage.CacheWriteTokens * CacheWriteUsdPerMillion) / 1_000_000m;
}

public static class SupportChatModels
{
    public static readonly IReadOnlyList<SupportChatModel> All =
    [
        new("claude-haiku-5-5", 0.10m, 0.50m, 0.01m, 0.125m),
        new("claude-sonnet-5-5", 2m, 10m, 0.10m, 2.50m)
    ];

    public static IEnumerable<string> Ids => All.Select(model => model.Id);

    public static SupportChatModel? Find(string id) => All.FirstOrDefault(model => model.Id == id);
}
