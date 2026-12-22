using System.Net;
using System.Text;
using System.Text.Json;
using Anthropic;
using FluentAssertions;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Infrastructure.Anthropic;

namespace FpvBattle.Tests.SupportChat;

public class AnthropicSupportChatClientTests
{
    private const string Answer = """{"type":"text","text":"Your streak is 5 days."}""";

    private readonly StubApi _api = new();
    private readonly FakeToolbox _toolbox = new();
    private readonly AnthropicSupportChatClient _client;

    public AnthropicSupportChatClientTests()
    {
        _client = new AnthropicSupportChatClient(new AnthropicClient
        {
            ApiKey = "test",
            MaxRetries = 0,
            HttpClient = new HttpClient(_api)
        });
    }

    [Fact]
    public async Task ReplyAsync_ShouldCallTheToolAndSumTheUsageOfBothRounds()
    {
        _api.Responds("tool_use", ToolUse("call_1"));
        _api.Responds("end_turn", Answer);

        var reply = await AskAsync(maxToolCalls: 3);

        reply.Answer.Should().Be("Your streak is 5 days.");
        reply.Usage.Should().Be(new SupportChatUsage(InputTokens: 20, OutputTokens: 10, CacheReadTokens: 200, CacheWriteTokens: 4));
        reply.ToolCalls.Should().Equal("""get_pilot_streak {"pilotName":"Jack"}""");
        _toolbox.Calls.Should().Be(1);

        var toolResult = _api.Requests[1].GetProperty("messages")[2].GetProperty("content")[0];
        toolResult.GetProperty("tool_use_id").GetString().Should().Be("call_1");
    }

    [Fact]
    public async Task ReplyAsync_ShouldCacheOnlyTheInstructions()
    {
        _api.Responds("end_turn", Answer);

        await AskAsync(maxToolCalls: 3);

        var system = _api.Requests[0].GetProperty("system");
        system[0].GetProperty("cache_control").GetProperty("type").GetString().Should().Be("ephemeral");
        system[1].TryGetProperty("cache_control", out _).Should().BeFalse();
    }

    [Fact]
    public async Task ReplyAsync_ShouldNotRunToolsPastTheLimit()
    {
        _api.Responds("tool_use", ToolUse("call_1"), ToolUse("call_2"));
        _api.Responds("end_turn", Answer);

        await AskAsync(maxToolCalls: 1);

        _toolbox.Calls.Should().Be(1);
        _api.Requests[1].GetProperty("messages")[2].GetProperty("content")[1].GetProperty("is_error").GetBoolean().Should().BeTrue();
    }

    [Theory]
    [InlineData("refusal")]
    [InlineData("max_tokens")]
    public async Task ReplyAsync_ShouldDropAHalfWrittenAnswer(string stopReason)
    {
        _api.Responds(stopReason, Answer);

        var reply = await AskAsync(maxToolCalls: 3);

        reply.Answer.Should().BeNull();
        reply.Usage.InputTokens.Should().Be(10);
    }

    [Fact]
    public async Task ReplyAsync_ShouldKeepTheUsageSoFar_WhenALaterRoundFails()
    {
        _api.Responds("tool_use", ToolUse("call_1"));
        _api.Fails();

        var reply = await AskAsync(maxToolCalls: 3);

        reply.Answer.Should().BeNull();
        reply.Usage.InputTokens.Should().Be(10);
        reply.ToolCalls.Should().ContainSingle();
    }

    private Task<SupportChatModelReply> AskAsync(int maxToolCalls) => _client.ReplyAsync(
        new SupportChatModelRequest("claude-haiku-5-5", 600, maxToolCalls, "Instructions", "Current time", [], "How long is my streak?", _toolbox),
        CancellationToken.None);

    private static string ToolUse(string id) =>
        $$"""{"type":"tool_use","id":"{{id}}","name":"get_pilot_streak","input":{"pilotName":"Jack"},"caller":{"type":"direct"} }""";

    private sealed class StubApi : HttpMessageHandler
    {
        private readonly Queue<(HttpStatusCode Status, string Body)> _responses = new();

        public List<JsonElement> Requests { get; } = [];

        public void Responds(string stopReason, params string[] content) => _responses.Enqueue((HttpStatusCode.OK, $$"""
            {
              "id": "msg_1", "type": "message", "role": "assistant", "model": "claude-haiku-5-5",
              "content": [{{string.Join(',', content)}}],
              "stop_reason": "{{stopReason}}", "stop_sequence": null,
              "usage": { "input_tokens": 10, "output_tokens": 5, "cache_read_input_tokens": 100, "cache_creation_input_tokens": 2 }
            }
            """));

        public void Fails() => _responses.Enqueue(((HttpStatusCode)529,
            """{"type":"error","error":{"type":"overloaded_error","message":"Overloaded"}}"""));

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests.Add(JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct)).RootElement);
            var (status, body) = _responses.Dequeue();
            return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }

    private sealed class FakeToolbox : ISupportChatToolbox
    {
        public int Calls { get; private set; }

        public IReadOnlyList<SupportChatToolDefinition> Tools { get; } =
        [
            new("get_pilot_streak", "Get a pilot's streak", JsonDocument.Parse("""{"type":"object","properties":{"pilotName":{"type":"string"}},"required":["pilotName"]}""").RootElement)
        ];

        public Task<SupportChatToolResult> CallAsync(string name, JsonElement input, CancellationToken ct)
        {
            Calls++;
            return Task.FromResult(new SupportChatToolResult("""{"dayStreak":5}""", IsError: false));
        }
    }
}
