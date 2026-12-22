using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;
using FpvBattle.Application.Features.SupportChat;
using Serilog;

namespace FpvBattle.Infrastructure.Anthropic;

public class AnthropicSupportChatClient : ISupportChatModelClient
{
    private static readonly ILogger Log = Serilog.Log.ForContext<AnthropicSupportChatClient>();

    private const string ToolLimitReached = "Tool call limit reached. Answer with what you already know.";

    private readonly AnthropicClient _client;

    public AnthropicSupportChatClient(AnthropicClient client)
    {
        _client = client;
    }

    public async Task<SupportChatModelReply> ReplyAsync(SupportChatModelRequest request, CancellationToken ct)
    {
        var tools = request.Toolbox.Tools.Select(ToTool).ToList();
        var messages = ToMessages(request.History, request.Question);
        var usage = SupportChatUsage.None;
        var toolCalls = new List<string>();

        try
        {
            // Calls past the limit get an error result, so the model answers in the round after them.
            for (var round = 0; round <= request.MaxToolCalls + 1; round++)
            {
                var response = await _client.Messages.Create(ToParams(request, messages, tools), ct);
                usage += ToUsage(response.Usage);

                // A refusal can carry a half-written answer that must not be shown or sent back as history.
                if (response.StopReason == StopReason.Refusal)
                    return NoAnswer();

                if (response.StopReason == StopReason.MaxTokens)
                {
                    Log.Warning("Support chat answer was cut off at {MaxOutputTokens} output tokens", request.MaxOutputTokens);
                    return NoAnswer();
                }

                var toolUses = response.Content.Select(block => block.Value).OfType<ToolUseBlock>().ToList();

                if (response.StopReason != StopReason.ToolUse || toolUses.Count == 0)
                    return new SupportChatModelReply(TextOf(response), usage, toolCalls);

                messages.Add(new AssistantMessageParam { Content = response.Content.Select(block => new ContentBlockParam(block.Json)).ToList() });
                messages.Add(new UserMessageParam { Content = await CallToolsAsync(request, toolUses, toolCalls, ct) });
            }

            Log.Warning("Support chat model kept calling tools past the limit of {MaxToolCalls}", request.MaxToolCalls);
        }
        catch (Exception exception)
        {
            Log.Error(exception, "Support chat model call failed");
        }

        return NoAnswer();

        SupportChatModelReply NoAnswer() => new(null, usage, toolCalls);
    }

    private static async Task<List<ContentBlockParam>> CallToolsAsync(
        SupportChatModelRequest request,
        IReadOnlyList<ToolUseBlock> toolUses,
        List<string> toolCalls,
        CancellationToken ct)
    {
        var results = new List<ContentBlockParam>();

        foreach (var toolUse in toolUses)
        {
            var input = JsonSerializer.SerializeToElement(toolUse.Input);
            toolCalls.Add($"{toolUse.Name} {input.GetRawText()}");

            var result = toolCalls.Count <= request.MaxToolCalls
                ? await request.Toolbox.CallAsync(toolUse.Name, input, ct)
                : new SupportChatToolResult(ToolLimitReached, IsError: true);

            results.Add(new ToolResultBlockParam { ToolUseID = toolUse.ID, Content = result.Content, IsError = result.IsError });
        }

        return results;
    }

    private static MessageCreateParams ToParams(SupportChatModelRequest request, List<MessageParam> messages, List<ToolUnion> tools) => new()
    {
        Model = request.Model,
        MaxTokens = request.MaxOutputTokens,
        System = new List<TextBlockParam>
        {
            new() { Text = request.CachedInstructions, CacheControl = new CacheControlEphemeral() },
            new() { Text = request.Context }
        },
        Messages = messages,
        Tools = tools,
        Thinking = new ThinkingConfigAdaptive(),
        OutputConfig = new OutputConfig { Effort = Effort.Low }
    };

    private static List<MessageParam> ToMessages(IReadOnlyList<SupportChatExchange> history, string question)
    {
        var messages = new List<MessageParam>();

        foreach (var exchange in history)
        {
            messages.Add(new UserMessageParam { Content = exchange.Question });
            messages.Add(new AssistantMessageParam { Content = exchange.Answer });
        }

        messages.Add(new UserMessageParam { Content = question });
        return messages;
    }

    private static ToolUnion ToTool(SupportChatToolDefinition definition)
    {
        var schema = definition.InputSchema;

        return new Tool
        {
            Name = definition.Name,
            Description = definition.Description,
            InputSchema = new InputSchema
            {
                Properties = schema.TryGetProperty("properties", out var properties)
                    ? properties.EnumerateObject().ToDictionary(property => property.Name, property => property.Value.Clone())
                    : new Dictionary<string, JsonElement>(),
                Required = schema.TryGetProperty("required", out var required)
                    ? required.EnumerateArray().Select(name => name.GetString()!).ToList()
                    : []
            }
        };
    }

    private static string? TextOf(Message response)
    {
        var text = string.Join("\n\n", response.Content.Select(block => block.Value).OfType<TextBlock>().Select(block => block.Text)).Trim();
        return text.Length == 0 ? null : text;
    }

    private static SupportChatUsage ToUsage(Usage usage) => new(
        usage.InputTokens,
        usage.OutputTokens,
        usage.CacheReadInputTokens ?? 0,
        usage.CacheCreationInputTokens ?? 0);
}
