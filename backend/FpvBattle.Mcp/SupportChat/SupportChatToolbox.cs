using System.Text.Json;
using FpvBattle.Application.Features.SupportChat;
using Microsoft.Extensions.AI;
using ModelContextProtocol;
using Serilog;

namespace FpvBattle.Mcp.SupportChat;

public class SupportChatToolbox : ISupportChatToolbox
{
    // Keeps one runaway result from filling the model's context and the bill.
    private const int MaxResultLength = 8_000;

    private static readonly ILogger Log = Serilog.Log.ForContext<SupportChatToolbox>();

    private readonly IReadOnlyList<AIFunction> _functions;
    private readonly IServiceProvider _services;

    public SupportChatToolbox(IReadOnlyList<AIFunction> functions, IServiceProvider services)
    {
        _functions = functions;
        _services = services;
        Tools = functions.Select(f => new SupportChatToolDefinition(f.Name, f.Description, f.JsonSchema)).ToList();
    }

    public IReadOnlyList<SupportChatToolDefinition> Tools { get; }

    public async Task<SupportChatToolResult> CallAsync(string name, JsonElement input, CancellationToken ct)
    {
        var function = _functions.FirstOrDefault(f => f.Name == name);

        if (function is null)
            return new SupportChatToolResult($"There is no tool named '{name}'", IsError: true);

        var arguments = new AIFunctionArguments(
            input.ValueKind == JsonValueKind.Object
                ? input.EnumerateObject().ToDictionary(property => property.Name, property => (object?)property.Value)
                : new Dictionary<string, object?>())
        {
            Services = _services
        };

        try
        {
            var result = await function.InvokeAsync(arguments, ct);
            var json = JsonSerializer.Serialize(result, McpJsonUtilities.DefaultOptions);

            return new SupportChatToolResult(Truncate(json), IsError: false);
        }
        catch (McpException exception)
        {
            return new SupportChatToolResult(exception.Message, IsError: true);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Log.Error(exception, "Support chat tool {Tool} failed", name);
            return new SupportChatToolResult("The tool failed. Answer without this data.", IsError: true);
        }
    }

    private static string Truncate(string json) =>
        json.Length <= MaxResultLength ? json : $"{json[..MaxResultLength]}... (cut: the result was too long)";
}
