using Anthropic;
using FpvBattle.Application.Features.SupportChat;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FpvBattle.Infrastructure.Anthropic;

public static class AnthropicServiceExtensions
{
    public static IServiceCollection AddAnthropicSupportChat(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AnthropicOptions>(configuration.GetSection(AnthropicOptions.SectionName));
        services.AddSingleton(provider =>
        {
            var apiKey = provider.GetRequiredService<IOptions<AnthropicOptions>>().Value.ApiKey;

            // Without a configured key the client falls back to the ANTHROPIC_API_KEY environment variable.
            return string.IsNullOrEmpty(apiKey) ? new AnthropicClient() : new AnthropicClient { ApiKey = apiKey };
        });
        services.AddScoped<ISupportChatModelClient, AnthropicSupportChatClient>();
        return services;
    }
}
