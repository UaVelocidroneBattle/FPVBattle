using FpvBattle.Application.Features.PilotComparison.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FpvBattle.Application.Features.PilotComparison;

public static class PilotComparisonServiceExtensions
{
    public static IServiceCollection AddPilotComparison(this IServiceCollection services)
    {
        services.AddScoped<PilotComparisonService>();

        return services;
    }
}
