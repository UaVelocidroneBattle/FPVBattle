# MCP Tools

The MCP server at `/mcp` (`FpvBattle.Mcp`, protected by the `X-MCP-API-Key` header) gives Claude read-only access to competition and pilot data. The [AI support chat](support-chat.md) calls the same tool classes in-process, so none of them writes. Corrections go through the admin pages. A new `[McpServerTool]` method becomes a chat tool too, so keep it read-only and its result small.

## Tools

| Tool | Returns |
|---|---|
| `get_cup_ids` | The enabled cup ids |
| `get_current_competitions` | The open competition in each cup: track, scene, closing time, quad of the day, pilots flown so far and when the last new or improved time was registered |
| `get_competition` | One cup's competition by the UTC date it started, with its state |
| `get_leaderboard_for_competition` | A day's leaderboard: the top rows (10 by default, 50 at most) and, when a pilot is named, that pilot's row. Ranks and points are within the pilot's league, which is null in a cup without leagues |
| `get_season_leaderboard` | A month's season standings (`yyyy-MM`), shaped like the day leaderboard |
| `find_pilot` | Up to 5 pilots whose name contains the text, ignoring case: the exact match first, then the most recently active |
| `get_pilot_profile` | Country, race days, streak, spare freezies, patron, team, rating and league per cup, and the achievements earned |
| `get_pilot_streak` | Streak, the last 7 days with whether each counted (today first), spare freezies, the streak that earns the next freezie, an admin freeze date and recent freezies |

## Shared rules

- Questions about one day's points are answered from `get_leaderboard_for_competition` with the pilot's name, which returns their league, rank, points and quad.
- Results stay small: lists are capped, race times are formatted (`1:01.234`) and only the fields an answer needs are returned.
- Pilot names are case sensitive. A tool given an unknown name fails with an `McpException` whose message lists similar names, so the caller can retry with the right spelling.
- Dates are UTC. A competition day starts at the cup's start time (00:03) and closes 2 minutes before the next start (`ScheduleOptions.GetClosingTime`). Which times count for a streak day is decided in one place, `TrackTimeDeltaQueries.CountingForStreakDays`, shared with the nightly streak job and the streak warning (see [day-streaks.md](day-streaks.md#counting)).
- Tests: `FpvBattle.Tests/McpTools`.
