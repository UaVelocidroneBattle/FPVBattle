using System.Text.Json;

namespace FpvBattle.Application.Features.SupportChat;

public interface ISupportChatToolbox
{
    IReadOnlyList<SupportChatToolDefinition> Tools { get; }

    Task<SupportChatToolResult> CallAsync(string name, JsonElement input, CancellationToken ct);
}

public interface ISupportChatToolboxFactory
{
    ISupportChatToolbox CreateFor(string userId);
}

public sealed record SupportChatToolDefinition(string Name, string Description, JsonElement InputSchema);

public sealed record SupportChatToolResult(string Content, bool IsError);
