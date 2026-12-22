# FPV Battle Documentation

How FPV Battle works, one feature per file. For what the project is, see the [README](../README.md); for architecture and coding conventions, see [CLAUDE.md](../CLAUDE.md) and [`.claude/conventions/`](../.claude/conventions/).

## Features

| Doc | Covers |
|---|---|
| [competitions.md](competitions.md) | Cups, the daily cycle, track selection, restarting the track, the nightly track sync, track rating, points, seasons |
| [quad-of-the-day.md](quad-of-the-day.md) | How the day's quad is chosen and how it changes scoring |
| [day-streaks.md](day-streaks.md) | Day streaks, freezies, admin freezes and warnings |
| [leagues.md](leagues.md) | Pace rating (Global Rating) and monthly leagues |
| [pilot-comparison.md](pilot-comparison.md) | The Compare pilots page: reference and rival, the gap, the record and suggested rivals |
| [achievements.md](achievements.md) | How achievements are checked, and the full catalogue |
| [teams.md](teams.md) | Teams, roles, invites, join requests, membership history and team competition |
| [accounts.md](accounts.md) | Google sign-in, roles, fly-to-verify pilot linking, account deletion |
| [notifications.md](notifications.md) | The in-app notification bell |
| [bots.md](bots.md) | What the Telegram and Discord bots post, and the Telegram commands |
| [patreon.md](patreon.md) | Patreon sync, patron announcements and freezie rewards |
| [track-scheduling.md](track-scheduling.md) | Admins and patrons scheduling tracks into a cup's queue, and the patron monthly limits per tier |
| [support-chat.md](support-chat.md) | The AI support chat: the ask endpoint, limits, prompt, tools, conversation storage, settings and the knowledge base |
| [mcp-tools.md](mcp-tools.md) | The read-only MCP tools at `/mcp`: what each returns and the rules they share |
| [observability.md](observability.md) | OpenTelemetry traces, metrics and logs, OTLP export to Grafana Cloud, and the starter dashboard |

## Architectural decision records

| ADR | Decision |
|---|---|
| [0001](adr/0001-hangfire-for-background-jobs.md) | Hangfire for background jobs |
| [0002](adr/0002-sqlite-for-data-storage.md) | SQLite for data storage |
| [0003](adr/0003-react-spa-with-zustand-and-openapi-client.md) | React SPA with Zustand and a generated OpenAPI client |
| [0004](adr/0004-removed-vote-reminder.md) | Removed the vote reminder |

To record a new decision, copy [adr/template.md](adr/template.md) to the next number (`0005-kebab-case-title.md`).

## Keeping docs current

- Update a feature's doc together with the code that changes its behaviour.
- When pilots would notice the change, update the support chat's [knowledge base](support-chat.md#knowledge-base) too.
- Describe rules and behaviour, and name the classes that own them, so a reader can jump to the code.
- Add a row to the table above when adding a feature doc.
