using System.Diagnostics;
using FluentAssertions;
using FpvBattle.Web.Infrastructure.Telemetry;

namespace FpvBattle.Tests;

public class TelegramSpanFilterTests
{
    [Fact]
    public void OnEnd_ShouldDropSpan_WhenSpanCallsTelegramApi()
    {
        using var span = RecordedClientSpan("api.telegram.org");

        new TelegramSpanFilter().OnEnd(span);

        span.Recorded.Should().BeFalse();
    }

    [Fact]
    public void OnEnd_ShouldKeepSpan_WhenSpanCallsAnotherHost()
    {
        using var span = RecordedClientSpan("www.velocidrone.com");

        new TelegramSpanFilter().OnEnd(span);

        span.Recorded.Should().BeTrue();
    }

    private static Activity RecordedClientSpan(string host)
    {
        var span = new Activity("POST").Start();
        span.ActivityTraceFlags = ActivityTraceFlags.Recorded;
        span.SetTag("server.address", host);
        return span;
    }
}
