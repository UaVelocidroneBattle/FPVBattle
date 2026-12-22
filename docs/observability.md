# Observability

The web app reports traces, metrics and logs with OpenTelemetry. All of it is wired in `TelemetryRegistration` (`FpvBattle.Web/Infrastructure/Telemetry`).

## What is collected

| Signal | Source | Always on |
|---|---|---|
| Metrics | ASP.NET Core, Kestrel, HttpClient, DNS, .NET runtime, process, and Hangfire jobs (meter `FpvBattle.Hangfire`, see the [library README](../backend/FpvBattle.Hangfire.Metrics/README.md)). `/mcp` is left out of the HTTP request metrics so its long streaming connections don't skew latency | Yes, scraped from `/metrics` (basic auth from `PrometheusAuth`) |
| Traces | Incoming HTTP requests and outgoing HttpClient calls (Velocidrone, Discord, Patreon). Not traced: `/metrics` (Prometheus polling), `/mcp` (a streaming connection held open for minutes), and Telegram Bot API calls (`TelegramSpanFilter`: the bot token is in every URL, and the `getUpdates` long poll lasts ~50 s) | Only when OTLP export is configured |
| Logs | Serilog events at Information and above, with trace and span ids when written inside a request | Only when OTLP export is configured |

Console logging stays as it is, so `docker logs` keeps working whether OTLP is on or off.

Every signal carries the resource attributes `service.name = FpvBattle.Web` and `deployment.environment.name` (the ASP.NET Core environment).

## OTLP export

Export is switched on by the standard OpenTelemetry settings. They are read from configuration, so they work as top-level keys in `appsettings.Production.json` as well as environment variables. When `OTEL_EXPORTER_OTLP_ENDPOINT` is empty nothing is pushed and tracing is not even registered. The same settings drive the OpenTelemetry SDK (traces, metrics) and the Serilog OTLP sink (logs), so there is one place to configure.

| Setting | Value | Where |
|---|---|---|
| `OTEL_EXPORTER_OTLP_ENDPOINT` | Base OTLP URL, without `/v1/...`. The SDK and the sink append `/v1/traces`, `/v1/metrics` and `/v1/logs` | Production settings file or environment variable |
| `OTEL_EXPORTER_OTLP_HEADERS` | `Authorization=Basic%20<base64 of instanceId:token>`. The `%20` is a URL-encoded space and is decoded before sending | Production settings file or environment variable. This is a secret |
| `OTEL_EXPORTER_OTLP_PROTOCOL` | `http/protobuf` | Defaults in `appsettings.json`; override only for a gRPC collector |

Optional standard settings also work, for example `OTEL_METRIC_EXPORT_INTERVAL` (milliseconds, default 60000).

## Grafana Cloud setup

1. Create a free Grafana Cloud stack.
2. In the stack, open **Connections → Add new connection → OpenTelemetry (OTLP)** and create a token with the `metrics:write`, `logs:write` and `traces:write` scopes.
3. The page shows the environment variables to use. Copy `OTEL_EXPORTER_OTLP_ENDPOINT` (looks like `https://otlp-gateway-prod-<region>.grafana.net/otlp`) and `OTEL_EXPORTER_OTLP_HEADERS` (`Authorization=Basic%20...`).
4. Add both as top-level keys to `appsettings.Production.json` on the server, next to the other secrets (or as container environment variables), and recreate the container.
5. Import the starter dashboard [`grafana/fpv-battle-dashboard.json`](grafana/fpv-battle-dashboard.json) (**Dashboards → New → Import**) and pick the stack's Prometheus, Loki and Tempo data sources. The Slow requests table lists server spans longer than 100 ms from Tempo. The Exceptions row counts log entries that carry an exception: the OpenTelemetry sink attaches `exception.type`, which Loki stores as `exception_type`.
6. For the dashboard's Uptime row, create two Synthetic Monitoring HTTP checks (**Testing & synthetics → Synthetics**): `fpv-battle-frontend` on `https://fpv-battle.fun/` and `fpv-battle-api` on `https://velocidrone-bot.gorbach.dev/api/health`. The row reads their `probe_success` metric, and a check counts as up while at least one probe passes.

Data shows up in Explore within a minute or two: metrics in the Prometheus data source (`job="FpvBattle.Web"`), logs in Loki (`{service_name="FpvBattle.Web"}`), and traces in Tempo (service `FpvBattle.Web`). Log lines carry the trace id, so a slow or failing request can be followed from its trace to its logs.

## Metric names in Grafana

Grafana Cloud converts OTLP metric names to Prometheus style: dots become underscores, the unit is appended and counters get `_total`. The ones the dashboard uses:

| OpenTelemetry name | Prometheus name |
|---|---|
| `http.server.request.duration` (histogram, s) | `http_server_request_duration_seconds_bucket`, `_count`, `_sum` |
| `hangfire.job.executions` (counter) | `hangfire_job_executions_total` |
| `hangfire.job.duration` (histogram, s) | `hangfire_job_duration_seconds_bucket` |
| `hangfire.job.active` (up-down counter) | `hangfire_job_active` |

Attributes become labels the same way: `http.route` → `http_route`, `job.name` → `job_name`, `job.status` → `job_status`. If a dashboard panel stays empty, look the metric up in Explore's metrics browser to check its exact name.
