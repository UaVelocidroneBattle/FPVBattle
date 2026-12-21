using FluentAssertions;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatSettingsProviderTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;
    private readonly SupportChatSettingsProvider _provider;

    public SupportChatSettingsProviderTests()
    {
        _connection.Open();
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(_connection)
            .Options);
        _db.Database.EnsureCreated();

        _provider = new SupportChatSettingsProvider(_db, new MemoryCache(new MemoryCacheOptions()));
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetAsync_ShouldReturnSeededDefaults_WithChatSwitchedOff()
    {
        var settings = await _provider.GetAsync(CancellationToken.None);

        settings.Enabled.Should().BeFalse();
        settings.Model.Should().Be("claude-haiku-5-5");
        settings.MessagesPerUserPerDay.Should().Be(30);
        settings.MonthlyBudgetUsd.Should().Be(10);
    }

    [Fact]
    public async Task UpdateAsync_ShouldSaveChangeAndAuthor_AndServeItOnTheNextRead()
    {
        var admin = new ApplicationUser { UserName = "admin@example.com", Email = "admin@example.com" };
        _db.Users.Add(admin);
        await _db.SaveChangesAsync();
        await _provider.GetAsync(CancellationToken.None);

        await _provider.UpdateAsync(settings => settings.Enabled = true, admin.Id, CancellationToken.None);

        var updated = await _provider.GetAsync(CancellationToken.None);
        updated.Enabled.Should().BeTrue();
        updated.UpdatedByUserId.Should().Be(admin.Id);
    }
}
