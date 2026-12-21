# AI Support Chat

A chat on the website where signed-in users ask how FPV Battle works and about their own results. It answers from a plain-words knowledge base and reads data through the [MCP tools](mcp-tools.md). It never changes anything. Work in progress: only the settings exist so far.

## Settings

The settings are one row in `SupportChatSettings` (`Id = 1`), edited on the admin **Support Chat → Settings** page and read through `SupportChatSettingsProvider`, which caches the row and drops the cache on save, so a change applies to the next message.

| Setting | Default | Meaning |
|---|---|---|
| Enabled | off | The chat answers only when this is on. The migration seeds it off, so a deploy never switches the chat on |
| Model | `claude-haiku-5-5` | The Claude model, from `SupportChatModels.All` |
| Messages per user per day | 30 | Questions one user may ask in a UTC day |
| Max message length | 500 | Characters per question |
| Max turns per conversation | 10 | Questions before the user has to start a new conversation |
| Max tool calls per answer | 3 | Data lookups the model may make for one answer |
| Max output tokens | 600 | Length cap for one answer |
| Monthly budget, USD | 10 | Spend after which the chat stops answering until the next month |

The page also shows who changed the settings last and when (`UpdatedByUserId`, set to null if that account is deleted).
