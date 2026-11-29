using System.Diagnostics;
using OpenTelemetry;

namespace FpvBattle.Web.Infrastructure.Telemetry;

// Telegram Bot API calls are not traced: the bot token is part of every request URL (/bot<token>/<method>),
// and the getUpdates long poll holds a connection for ~50 s by design.
public sealed class TelegramSpanFilter : BaseProcessor<Activity>
{
    private const string TelegramApiHost = "api.telegram.org";

    public override void OnEnd(Activity activity)
    {
        if (activity.GetTagItem("server.address") is TelegramApiHost)
            activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
    }
}
