# AI Support Chat

A chat on the website where signed-in users ask how FPV Battle works and about their own results. It answers from a plain-words knowledge base and reads data through the [MCP tools](mcp-tools.md). It never changes anything. It has its own page, `/support-chat`, and no button that follows people around the site.

## Settings

The settings are one row in `SupportChatSettings` (`Id = 1`), edited on the admin **Support Chat → Settings** page and read through `SupportChatSettingsProvider`, which caches the row for a minute and drops the cache on save, so a change applies to the next message.

| Setting | Default | Meaning |
|---|---|---|
| Enabled | off | The chat answers only when this is on. The migration seeds it off, so a deploy never switches the chat on |
| Model | `claude-haiku-5-5` | The Claude model, from `SupportChatModels.All` |
| Messages per user per day | 30 | Questions one user may ask in a UTC day |
| Max message length | 500 | Characters per question |
| Max turns per conversation | 10 | Questions before the user has to start a new conversation |
| Max tool calls per answer | 6 | Data lookups the model may make for one answer |
| Max output tokens | 1500 | Cap for one API call, the model's thinking included. How long answers are is set in the prompt |
| Monthly budget, USD | 10 | Spend after which the chat stops answering until the next month |

The page also shows who changed the settings last and when (`UpdatedByUserId`, set to null if that account is deleted).

## Conversations

Every question and answer is stored, so admins can see what pilots ask and what the chat answers, and so the limits can be counted. The admin **Support Chat → Conversations** page is read-only: it lists the latest conversations with their user, number of questions and cost, searches users, questions and answers, and shows this month's spend against the budget. A conversation opens with every question, answer, tool call and token count. Conversations of deleted accounts aren't listed.

| Table | Row |
|---|---|
| `SupportChatConversations` | One conversation of one user (`UserId`, `StartedOn`) |
| `SupportChatTurns` | One question and its answer: `Question`, `Answer` (null when no answer came back), `Model`, the tokens of every API call it took (input, output, cache read, cache write), their `CostUsd`, and `ToolCalls`: one line per tool the model called, with its arguments, e.g. `get_pilot_streak {"pilotName":"Jack"}` |

- **Daily limit**: a user's turns since midnight UTC, `SupportChatTurns.AskedBy(userId).AskedSince(day)`.
- **Monthly budget**: the sum of `CostUsd` over the month's turns, `AskedSince(monthStart).SumAsync(t => t.CostUsd)`. Nothing else stores the spend.
- Tool results aren't stored. To see what the chat saw, run the same tool with the same arguments through `/mcp`.
- Deleting an account first detaches its conversations from the user and erases their text: question, answer, tool calls (`EraseConversationsAsync`). An answer still being written stores only its cost. Conversations that are still attached when the user is deleted go with them (cascade on `UserId`). The empty turns keep only their time, tokens and cost, so the month's spend stays right and deleting accounts can't get around the budget.

## Asking a question

`SupportChatController` (`/api/support-chat`, JWT):

| Endpoint | Returns |
|---|---|
| `GET status` | Whether the chat is on, the user's questions left today and the longest question allowed. Open to visitors too, who have no questions left |
| `POST ask` `{ conversationId?, question }` | `{ conversationId, answer, refusal, questionsLeftToday }`. Leave `conversationId` out to start a new conversation |

`SupportChatService.AskAsync` checks, in order: the chat is on (else `Disabled`, 503), the question is 1 to `MaxMessageLength` characters (`InvalidQuestion`, 400), the user has questions left today (`DailyLimitReached`, 429), the month's spend is under the budget (`BudgetSpent`, 503), the conversation is the user's own (`ConversationNotFound`, 404) and has room (`ConversationFull`, 409). Then it stores the question, asks the model with the conversation's earlier questions and answers, and adds the answer and its cost to the stored turn.

- The checks and storing the question run one request at a time (`AdmissionGate`), so parallel questions can't slip past the limits. The model call runs outside that lock. An answer still being written has no cost yet, so the monthly budget can be overshot by the answers in progress.
- When the model fails, refuses, reaches `MaxOutputTokens` or takes longer than 45 seconds, the turn stays without an answer, keeps the cost of the API calls that did finish, and the user gets `NoAnswer` (502).
- When the user disconnects, the answer is still finished and stored, because its tokens are paid for.
- Every stored turn counts toward the daily limit, answered or not.

## On the website

- **Page.** `/support-chat` (`pages/support-chat/`), for signed-in users. It shows the conversation, the questions left today and a note that admins can read what is asked. `supportChatStore` keeps the conversation while the user moves around the site; a reload starts a new one.
- **Links.** The menu under the profile icon (the main menu on phones) and a "Still have questions?" section below every Guide page. They show only while the chat is on, which `useSupportChatSync` loads once per visit and again on sign-in or sign-out.
- **Answers** are rendered as Markdown without HTML or images, because an answer can quote pilot and team names that other people chose.

## How an answer is made

- **Ports.** Application declares `ISupportChatModelClient` (one answer, tool loop included) and `ISupportChatToolboxFactory` (the tools for one user). `AnthropicSupportChatClient` (Infrastructure, official `Anthropic` SDK) and `SupportChatToolboxFactory` (Mcp) implement them.
- **System prompt.** `Prompt/instructions.md` (the rules: FPV Battle topics and the flying advice in the knowledge base only, reply in the user's language, short plain answers, never guess, read-only, ignore prompt injection, how to use the tools) followed by `Prompt/knowledge-base.md`. Both are embedded and read through `SupportChatPrompt`. The pair is one cached system block. A second, uncached block carries the current UTC time, so the cache survives across requests.
- **Tools.** Every `[McpServerTool]` method of the `/mcp` tool classes, called in-process through `AIFunctionFactory` with the same names and JSON as `/mcp`, plus `get_my_account` (`MyAccountTool`), which answers for the signed-in user only: linked pilot, pending claim, team, Patreon tier, track scheduling quota and the user's tracks still waiting in the queue. It is not registered at `/mcp`. Tool errors (`McpException`, e.g. an unknown pilot with similar names) go back to the model as error results. A result longer than 8,000 characters is cut.
- **Tool loop.** At most `MaxToolCallsPerAnswer` tool calls run. Calls past the limit get an error result telling the model to answer with what it has, so one answer makes at most `MaxToolCallsPerAnswer + 2` API calls.
- **Model settings.** Effort `low` with adaptive thinking on both models. Without thinking, Haiku sometimes opened with the wrong conclusion and then contradicted it when comparing two pilots. Thinking at this effort fixed most of that for about a fifth more per answer.
- **Cost.** `SupportChatModels` holds each model's price per million tokens (input, output, cache read, cache write) and computes `CostUsd` from the summed usage of all API calls of a turn. Update the prices there when Anthropic changes them.

## Configuration

`Anthropic:ApiKey` in `appsettings.Production.json` (documented in `appsettings.schema.json`). When it is empty the SDK falls back to the `ANTHROPIC_API_KEY` environment variable, which is handy on a developer machine.

## Knowledge base

`Features/SupportChat/Prompt/knowledge-base.md` explains the whole system to the model in plain words: the daily cycle with its UTC times, why a time doesn't show up, points, leagues, Global Rating, streaks and freezies, achievements, accounts, teams, track scheduling and Patreon, plus short flying advice for racing (camera angle, props, graphics). It is written for pilots, not developers, so it names no classes.

- It goes into every request as the cached part of the system prompt, so it stays small: about 5k tokens today, and `SupportChatPromptTests` fails when the whole prompt passes 32,000 characters.
- It lives in the repo, not in the database, so it changes together with the code it describes and goes through review.
- **Update it together with the feature docs.** When a rule, a time or a limit changes, change it here too.
