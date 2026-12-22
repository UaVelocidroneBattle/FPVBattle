using FluentAssertions;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using FpvBattle.Web.Controllers.Admin.SupportChat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatConversationsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;
    private readonly SupportChatConversationsController _controller;

    public SupportChatConversationsControllerTests()
    {
        _connection.Open();
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(_connection)
            .Options);
        _db.Database.EnsureCreated();

        var settings = new SupportChatSettingsProvider(_db, new MemoryCache(new MemoryCacheOptions()));
        _controller = new SupportChatConversationsController(_db, new SupportChatService(_db, settings, null!, null!), settings);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task Index_ShouldSummariseEachConversationAndTheMonthsSpend()
    {
        AddConversation("jack@example.com", ("What is a freezie?", "A saved day."), ("And a league?", null));
        AddConversation(null, ("", null));

        var page = await IndexAsync();

        var row = page.Conversations.Should().ContainSingle().Subject;
        row.Should().BeEquivalentTo(new
        {
            UserEmail = "jack@example.com",
            FirstQuestion = "What is a freezie?",
            Questions = 2,
            Unanswered = 1,
            CostUsd = 0.002m
        });
        page.SpentThisMonthUsd.Should().Be(0.003m);
        page.MonthlyBudgetUsd.Should().Be(10m);
    }

    [Theory]
    [InlineData("jack@", "jack@example.com")]
    [InlineData("whoop", "anna@example.com")]
    [InlineData("там?", "anna@example.com")]
    [InlineData("ФРІЗ", "jack@example.com")]
    public async Task Index_ShouldSearchUsersQuestionsAndAnswers(string search, string found)
    {
        AddConversation("jack@example.com", ("Що таке фріз?", "Збережений день."));
        AddConversation("anna@example.com", ("Які змагання є там?", "Open Class and Whoop Class."), ("Дякую", null));

        var page = await IndexAsync(search);

        page.Conversations.Should().ContainSingle().Which.UserEmail.Should().Be(found);
    }

    [Fact]
    public async Task Details_ShouldShowTheTurnsInOrder()
    {
        var id = AddConversation("jack@example.com", ("First", "One"), ("Second", "Two"));

        var page = (SupportChatConversationViewModel)((ViewResult)await _controller.Details(id, CancellationToken.None)).Model!;

        page.Turns.Select(turn => turn.Question).Should().Equal("First", "Second");
        page.UserEmail.Should().Be("jack@example.com");
    }

    [Fact]
    public async Task Details_ShouldReturnNotFound_WhenTheConversationDoesNotExist()
    {
        (await _controller.Details(Guid.NewGuid(), CancellationToken.None)).Should().BeOfType<NotFoundResult>();
    }

    private async Task<SupportChatConversationsViewModel> IndexAsync(string? search = null) =>
        (SupportChatConversationsViewModel)((ViewResult)await _controller.Index(search, CancellationToken.None)).Model!;

    private Guid AddConversation(string? email, params (string Question, string? Answer)[] turns)
    {
        var user = email is null ? null : new ApplicationUser { UserName = email, Email = email };

        if (user is not null)
            _db.Users.Add(user);

        var conversation = new SupportChatConversation
        {
            UserId = user?.Id,
            StartedOn = DateTime.UtcNow,
            Turns = turns.Select(turn => new SupportChatTurn
            {
                AskedOn = DateTime.UtcNow,
                Question = turn.Question,
                Answer = turn.Answer,
                Model = "claude-haiku-5-5",
                CostUsd = 0.001m
            }).ToList()
        };
        _db.Set<SupportChatConversation>().Add(conversation);
        _db.SaveChanges();
        return conversation.Id;
    }
}
