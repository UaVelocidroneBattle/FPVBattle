using FluentAssertions;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatStorageTests : IDisposable
{
    private static readonly DateTime Today = new(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;

    public SupportChatStorageTests()
    {
        _connection.Open();
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(_connection)
            .Options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AskedBy_AskedSince_ShouldCountOnlyTheUsersQuestionsOfTheDay()
    {
        var pilot = await AddConversationAsync("pilot@example.com", Today.AddHours(-1), Today.AddHours(9), Today.AddHours(10));
        await AddConversationAsync("other@example.com", Today.AddHours(11));

        var asked = await _db.Set<SupportChatTurn>().AskedBy(pilot.UserId!).AskedSince(Today).CountAsync();

        asked.Should().Be(2);
    }

    [Fact]
    public async Task CostUsd_ShouldSumInTheDatabase()
    {
        await AddConversationAsync("pilot@example.com", Today.AddHours(1), Today.AddHours(2));

        var spent = await _db.Set<SupportChatTurn>().AskedSince(Today).SumAsync(t => t.CostUsd);

        spent.Should().Be(0.003m);
    }

    private async Task<SupportChatConversation> AddConversationAsync(string email, params DateTime[] askedOn)
    {
        var user = new ApplicationUser { UserName = email, Email = email };
        _db.Users.Add(user);

        var conversation = new SupportChatConversation
        {
            UserId = user.Id,
            StartedOn = askedOn[0],
            Turns = askedOn.Select(asked => new SupportChatTurn
            {
                AskedOn = asked,
                Question = "Why did my streak reset?",
                Answer = "You missed a day.",
                Model = "claude-haiku-5-5",
                ToolCalls = """get_pilot_streak {"pilotName":"Jack"}""",
                CostUsd = 0.0015m
            }).ToList()
        };
        _db.Set<SupportChatConversation>().Add(conversation);

        await _db.SaveChangesAsync();
        return conversation;
    }
}
