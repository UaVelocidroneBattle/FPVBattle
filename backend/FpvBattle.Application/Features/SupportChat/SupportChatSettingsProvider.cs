using FpvBattle.Application.Persistence;
using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace FpvBattle.Application.Features.SupportChat;

public class SupportChatSettingsProvider
{
    private const string CacheKey = "support-chat-settings";

    private readonly IApplicationDbContext _db;
    private readonly IMemoryCache _cache;

    public SupportChatSettingsProvider(IApplicationDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<SupportChatSettings> GetAsync(CancellationToken ct)
    {
        if (_cache.TryGetValue(CacheKey, out SupportChatSettings? cached))
            return cached!;

        var settings = await _db.SupportChatSettings.AsNoTracking().SingleAsync(ct);
        _cache.Set(CacheKey, settings);
        return settings;
    }

    public async Task UpdateAsync(Action<SupportChatSettings> change, string updatedByUserId, CancellationToken ct)
    {
        var settings = await _db.SupportChatSettings.SingleAsync(ct);

        change(settings);
        settings.UpdatedOn = DateTime.UtcNow;
        settings.UpdatedByUserId = updatedByUserId;

        await _db.SaveChangesAsync(ct);
        _cache.Remove(CacheKey);
    }
}
