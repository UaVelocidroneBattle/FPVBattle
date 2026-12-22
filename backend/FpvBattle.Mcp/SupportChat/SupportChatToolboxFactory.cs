using System.Reflection;
using System.Text.Json;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Mcp.Tools;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace FpvBattle.Mcp.SupportChat;

// The chat calls the same read-only tool classes as /mcp, in-process, plus MyAccountTool for the signed-in user.
public class SupportChatToolboxFactory : ISupportChatToolboxFactory
{
    private static readonly IReadOnlyList<AIFunction> PublicTools = typeof(PilotsMcpTools).Assembly
        .GetTypes()
        .Where(type => type.GetCustomAttribute<McpServerToolTypeAttribute>() is not null)
        .SelectMany(type => type
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(method => method.GetCustomAttribute<McpServerToolAttribute>() is not null)
            .Select(method => CreateFunction(method, args => ActivatorUtilities.CreateInstance(args.Services!, type))))
        .ToList();

    private readonly IServiceProvider _services;

    public SupportChatToolboxFactory(IServiceProvider services)
    {
        _services = services;
    }

    public ISupportChatToolbox CreateFor(string userId)
    {
        var myAccount = CreateFunction(
            typeof(MyAccountTool).GetMethod(nameof(MyAccountTool.GetMyAccount))!,
            args => ActivatorUtilities.CreateInstance(args.Services!, typeof(MyAccountTool), userId));

        return new SupportChatToolbox([.. PublicTools, myAccount], _services);
    }

    private static AIFunction CreateFunction(MethodInfo method, Func<AIFunctionArguments, object> createInstance) =>
        AIFunctionFactory.Create(method, createInstance, new AIFunctionFactoryOptions
        {
            Name = JsonNamingPolicy.SnakeCaseLower.ConvertName(method.Name),
            SerializerOptions = McpJsonUtilities.DefaultOptions
        });
}
