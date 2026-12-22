using FpvBattle.Application.Features.SupportChat;
using Microsoft.Extensions.DependencyInjection;

namespace FpvBattle.Mcp.SupportChat;

public static class SupportChatToolsServiceExtensions
{
    public static IServiceCollection AddSupportChatTools(this IServiceCollection services)
    {
        services.AddScoped<ISupportChatToolboxFactory, SupportChatToolboxFactory>();
        return services;
    }
}
