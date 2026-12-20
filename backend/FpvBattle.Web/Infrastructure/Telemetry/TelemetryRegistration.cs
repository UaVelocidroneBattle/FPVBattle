using FpvBattle.Hangfire.Metrics;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;

namespace FpvBattle.Web.Infrastructure.Telemetry;

/// <summary>
/// Metrics are always served on /metrics for Prometheus. Traces, metrics and logs are also pushed over OTLP
/// (e.g. to Grafana Cloud) when the standard OTEL_EXPORTER_OTLP_* settings are present. See docs/observability.md.
/// </summary>
public static class TelemetryRegistration
{
    private const string OtlpEndpointKey = "OTEL_EXPORTER_OTLP_ENDPOINT";

    public static bool IsOtlpExportEnabled(this IConfiguration configuration) =>
        !string.IsNullOrWhiteSpace(configuration[OtlpEndpointKey]);

    public static void AddTelemetry(this WebApplicationBuilder builder)
    {
        var otel = builder.Services.AddOpenTelemetry();
        otel.ConfigureResource(resource => resource
            .AddService(builder.Environment.ApplicationName)
            .AddAttributes(ResourceAttributes(builder.Environment)));

        otel.WithMetrics(metrics => metrics
            .AddAspNetCoreInstrumentation()
            .AddProcessInstrumentation()
            .AddRuntimeInstrumentation()
            .AddSqlClientInstrumentation()
            .AddHangfireInstrumentation()
            .AddMeter("Microsoft.AspNetCore.Hosting")
            .AddMeter("Microsoft.AspNetCore.Server.Kestrel")
            .AddMeter("System.Net.Http")
            .AddMeter("System.Net.NameResolution")
            .AddPrometheusExporter());

        if (!builder.Configuration.IsOtlpExportEnabled())
            return;

        otel.WithTracing(tracing => tracing
            .AddAspNetCoreInstrumentation(options => options.Filter = IsTracedRequest)
            .AddSource("System.Net.Http")
            .AddProcessor<TelegramSpanFilter>());

        otel.UseOtlpExporter();
    }

    public static void WriteToOtlp(this LoggerConfiguration logger, IConfiguration configuration, IHostEnvironment environment)
    {
        // The SDK's exporters log every push through IHttpClientFactory; keep that out of the console and Loki.
        foreach (var exporter in new[] { "OtlpTraceExporter", "OtlpMetricExporter", "OtlpLogExporter" })
        {
            logger.MinimumLevel.Override($"System.Net.Http.HttpClient.{exporter}", LogEventLevel.Warning);
        }

        logger.WriteTo.OpenTelemetry(
            options =>
            {
                options.ResourceAttributes = ResourceAttributes(environment);
                options.RestrictedToMinimumLevel = LogEventLevel.Information;
            },
            getConfigurationVariable: key => configuration[key]);
    }

    private static Dictionary<string, object> ResourceAttributes(IHostEnvironment environment) => new()
    {
        ["service.name"] = environment.ApplicationName,
        ["deployment.environment.name"] = environment.EnvironmentName,
    };

    // /metrics is Prometheus polling, /api/health is uptime-probe polling,
    // and /mcp holds a streaming connection open for minutes by design.
    private static bool IsTracedRequest(HttpContext context) =>
        !context.Request.Path.StartsWithSegments("/metrics") &&
        !context.Request.Path.StartsWithSegments("/api/health") &&
        !context.Request.Path.StartsWithSegments("/mcp");
}
