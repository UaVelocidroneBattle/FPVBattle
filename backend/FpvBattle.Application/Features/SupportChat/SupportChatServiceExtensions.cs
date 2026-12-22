using Microsoft.Extensions.DependencyInjection;

namespace FpvBattle.Application.Features.SupportChat;

public static class SupportChatServiceExtensions
{
    public static IServiceCollection AddSupportChat(this IServiceCollection services)
    {
        services.AddScoped<SupportChatSettingsProvider>();
        services.AddScoped<SupportChatService>();
        return services;
    }
}
