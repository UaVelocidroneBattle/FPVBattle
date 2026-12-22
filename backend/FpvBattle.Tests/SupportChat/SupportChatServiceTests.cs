using System.Security.Claims;
using System.Text.Json;
using FluentAssertions;
using FpvBattle.Application.Features.PilotBinding.Services;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Application.Features.Teams;
using FpvBattle.Application.Features.Teams.Services;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using FpvBattle.Web.Controllers.Api.Profile;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatServiceTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;
    private readonly SupportChatSettingsProvider _settings;
    private readonly FakeModelClient _model = new();
    private readonly ApplicationUser _user;

    public SupportChatServiceTests()
    {
        _connection.Open();
        _db = CreateDb();
        _db.Database.EnsureCreated();

        _user = AddUser("pilot@example.com");
        _settings = new SupportChatSettingsProvider(_db, new MemoryCache(new MemoryCacheOptions()));

        ChangeSettings(settings => settings.Enabled = true);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AskAsync_ShouldStoreTheAnswerWithItsCostAndToolCalls()
    {
        _model.Reply = new SupportChatModelReply(
            "You missed Monday.",
            new SupportChatUsage(InputTokens: 1_000, OutputTokens: 200, CacheReadTokens: 5_000, CacheWriteTokens: 0),
            ["""get_pilot_streak {"pilotName":"Jack"}"""]);

        var outcome = await Service.AskAsync(_user.Id, null, "  Why did my streak reset?  ", CancellationToken.None);

        outcome.Answer.Should().Be("You missed Monday.");
        outcome.QuestionsLeftToday.Should().Be(29);

        var turn = await _db.Set<SupportChatTurn>().SingleAsync();
        turn.Question.Should().Be("Why did my streak reset?");
        turn.Conversation.Id.Should().Be(outcome.ConversationId!.Value);
        turn.CostUsd.Should().Be(0.00025m);
        turn.ToolCalls.Should().Be("""get_pilot_streak {"pilotName":"Jack"}""");
    }

    [Fact]
    public async Task AskAsync_ShouldSendEarlierAnswersOfTheConversation()
    {
        var first = await Service.AskAsync(_user.Id, null, "What is a freezie?", CancellationToken.None);

        await Service.AskAsync(_user.Id, first.ConversationId, "How do I get one?", CancellationToken.None);

        _model.LastRequest!.History.Should().ContainSingle()
            .Which.Should().Be(new SupportChatExchange("What is a freezie?", "An answer"));
    }

    [Fact]
    public async Task AskAsync_ShouldRefuse_WhenTheChatIsOff()
    {
        ChangeSettings(settings => settings.Enabled = false);

        var outcome = await Service.AskAsync(_user.Id, null, "Hi", CancellationToken.None);

        outcome.Refusal.Should().Be(SupportChatRefusal.Disabled);
        _model.LastRequest.Should().BeNull();
    }

    [Fact]
    public async Task AskAsync_ShouldRefuse_WhenTheDailyLimitIsUsed()
    {
        ChangeSettings(settings => settings.MessagesPerUserPerDay = 1);
        await Service.AskAsync(_user.Id, null, "First", CancellationToken.None);

        var outcome = await Service.AskAsync(_user.Id, null, "Second", CancellationToken.None);

        outcome.Refusal.Should().Be(SupportChatRefusal.DailyLimitReached);
        outcome.QuestionsLeftToday.Should().Be(0);
    }

    [Fact]
    public async Task AskAsync_ShouldRefuse_WhenTheMonthlyBudgetIsSpent()
    {
        ChangeSettings(settings => settings.MonthlyBudgetUsd = 0.001m);
        _model.Reply = _model.Reply with { Usage = new SupportChatUsage(10_000, 0, 0, 0) };
        await Service.AskAsync(_user.Id, null, "First", CancellationToken.None);

        var outcome = await Service.AskAsync(_user.Id, null, "Second", CancellationToken.None);

        outcome.Refusal.Should().Be(SupportChatRefusal.BudgetSpent);
    }

    [Fact]
    public async Task AskAsync_ShouldRefuse_WhenTheConversationBelongsToSomeoneElse()
    {
        var other = AddUser("other@example.com");
        var theirs = await Service.AskAsync(other.Id, null, "Hi", CancellationToken.None);

        var outcome = await Service.AskAsync(_user.Id, theirs.ConversationId, "Hi", CancellationToken.None);

        outcome.Refusal.Should().Be(SupportChatRefusal.ConversationNotFound);
    }

    [Fact]
    public async Task AskAsync_ShouldRefuse_WhenTheConversationIsFull()
    {
        ChangeSettings(settings => settings.MaxTurnsPerConversation = 1);
        var first = await Service.AskAsync(_user.Id, null, "First", CancellationToken.None);

        var outcome = await Service.AskAsync(_user.Id, first.ConversationId, "Second", CancellationToken.None);

        outcome.Refusal.Should().Be(SupportChatRefusal.ConversationFull);
    }

    [Fact]
    public async Task AskAsync_ShouldStoreTheQuestionAndItsCost_WhenNoAnswerComesBack()
    {
        _model.Reply = new SupportChatModelReply(null, new SupportChatUsage(10_000, 0, 0, 0), []);

        var outcome = await Service.AskAsync(_user.Id, null, "Hi", CancellationToken.None);

        outcome.Refusal.Should().Be(SupportChatRefusal.NoAnswer);
        outcome.QuestionsLeftToday.Should().Be(29);

        var turn = await _db.Set<SupportChatTurn>().SingleAsync();
        turn.Answer.Should().BeNull();
        turn.CostUsd.Should().Be(0.001m);
    }

    [Fact]
    public async Task AskAsync_ShouldStoreTheAnswer_WhenTheUserDisconnects()
    {
        using var request = new CancellationTokenSource();
        _model.BeforeReply = () =>
        {
            request.Cancel();
            return Task.CompletedTask;
        };

        await Service.AskAsync(_user.Id, null, "Hi", request.Token);

        (await _db.Set<SupportChatTurn>().SingleAsync()).Answer.Should().Be("An answer");
    }

    [Fact]
    public async Task AskAsync_ShouldCountAQuestionThatIsStillBeingAnswered()
    {
        ChangeSettings(settings => settings.MessagesPerUserPerDay = 1);
        var modelIsAnswering = new TaskCompletionSource();
        _model.BeforeReply = () => modelIsAnswering.Task;

        var first = Service.AskAsync(_user.Id, null, "First", CancellationToken.None);

        var second = await Service.AskAsync(_user.Id, null, "Second", CancellationToken.None);
        modelIsAnswering.SetResult();

        second.Refusal.Should().Be(SupportChatRefusal.DailyLimitReached);
        (await first).Answer.Should().Be("An answer");
    }

    [Fact]
    public async Task EraseConversationsAsync_ShouldLeaveOnlyAnonymousCosts()
    {
        var other = AddUser("other@example.com");
        _model.Reply = new SupportChatModelReply("An answer", new SupportChatUsage(10_000, 0, 0, 0), ["get_my_account {}"]);
        await Service.AskAsync(_user.Id, null, "My question", CancellationToken.None);
        await Service.AskAsync(other.Id, null, "Their question", CancellationToken.None);

        await Service.EraseConversationsAsync(_user.Id);
        await DeleteUserAsync();

        var turns = await _db.Set<SupportChatTurn>().OrderBy(t => t.Id).ToListAsync();
        turns.Sum(t => t.CostUsd).Should().Be(0.002m);
        ShouldHoldNoText(turns[0]);
        turns[1].Question.Should().Be("Their question");
    }

    [Fact]
    public async Task EraseConversationsAsync_ShouldKeepOutAnAnswerThatArrivesLater()
    {
        _model.Reply = new SupportChatModelReply("An answer", new SupportChatUsage(10_000, 0, 0, 0), ["get_my_account {}"]);
        _model.BeforeReply = async () =>
        {
            await Service.EraseConversationsAsync(_user.Id);
            await DeleteUserAsync();
        };

        await Service.AskAsync(_user.Id, null, "My question", CancellationToken.None);

        var turn = await _db.Set<SupportChatTurn>().SingleAsync();
        turn.CostUsd.Should().Be(0.001m);
        ShouldHoldNoText(turn);
    }

    [Fact]
    public async Task DeletingTheAccount_ShouldDeleteAQuestionAskedAfterTheErase()
    {
        await Service.EraseConversationsAsync(_user.Id);
        _model.BeforeReply = DeleteUserAsync;

        await Service.AskAsync(_user.Id, null, "My question", CancellationToken.None);

        (await _db.Set<SupportChatTurn>().AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task GetStatusAsync_ShouldTellVisitorsThatTheChatIsOn()
    {
        var status = await Service.GetStatusAsync(null, CancellationToken.None);

        status.Enabled.Should().BeTrue();
        status.QuestionsLeftToday.Should().Be(0);
    }

    [Fact]
    public async Task DeleteAccount_ShouldKeepTheMonthsSpend()
    {
        _model.Reply = new SupportChatModelReply("An answer", new SupportChatUsage(10_000, 0, 0, 0), []);
        await Service.AskAsync(_user.Id, null, "My question", CancellationToken.None);

        var deletion = await ProfileControllerOf(_user).DeleteAccount();

        deletion.Should().BeOfType<NoContentResult>();
        (await Service.SpentThisMonthAsync(CancellationToken.None)).Should().Be(0.001m);
        ShouldHoldNoText(await _db.Set<SupportChatTurn>().SingleAsync());
    }

    private static void ShouldHoldNoText(SupportChatTurn turn)
    {
        turn.Question.Should().BeEmpty();
        turn.Answer.Should().BeNull();
        turn.ToolCalls.Should().BeNull();
        turn.Conversation.UserId.Should().BeNull();
    }

    private async Task DeleteUserAsync()
    {
        _db.Users.Remove(_user);
        await _db.SaveChangesAsync();
    }

    private ProfileController ProfileControllerOf(ApplicationUser user)
    {
        var db = CreateDb();
        var userManager = new UserManager<ApplicationUser>(
            new UserStore<ApplicationUser>(db), null!, null!, null!, null!, null!, null!, null!, null!);
        var teams = new TeamService(db, Options.Create(new TeamSettings()), new RecordingPublisher());

        return new ProfileController(userManager, new PilotBindingService(db), teams, Service, db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, user.Id)], "test"))
                }
            }
        };
    }

    // A context per call, like the app's requests.
    private SupportChatService Service => new(CreateDb(), _settings, _model, new FakeToolboxFactory());

    private ApplicationDbContext CreateDb() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseLazyLoadingProxies()
        .UseSqlite(_connection)
        .Options);

    private ApplicationUser AddUser(string email)
    {
        var user = new ApplicationUser { UserName = email, Email = email };
        _db.Users.Add(user);
        _db.SaveChanges();
        return user;
    }

    private void ChangeSettings(Action<SupportChatSettings> change) =>
        _settings.UpdateAsync(change, _user.Id, CancellationToken.None).GetAwaiter().GetResult();

    private sealed class FakeModelClient : ISupportChatModelClient
    {
        public SupportChatModelReply Reply { get; set; } = new("An answer", SupportChatUsage.None, []);
        public Func<Task> BeforeReply { get; set; } = () => Task.CompletedTask;
        public SupportChatModelRequest? LastRequest { get; private set; }

        public async Task<SupportChatModelReply> ReplyAsync(SupportChatModelRequest request, CancellationToken ct)
        {
            LastRequest = request;
            await BeforeReply();
            return Reply;
        }
    }

    private sealed class FakeToolboxFactory : ISupportChatToolboxFactory
    {
        public ISupportChatToolbox CreateFor(string userId) => new EmptyToolbox();

        private sealed class EmptyToolbox : ISupportChatToolbox
        {
            public IReadOnlyList<SupportChatToolDefinition> Tools => [];

            public Task<SupportChatToolResult> CallAsync(string name, JsonElement input, CancellationToken ct) =>
                throw new InvalidOperationException("No tools in this test");
        }
    }
}
