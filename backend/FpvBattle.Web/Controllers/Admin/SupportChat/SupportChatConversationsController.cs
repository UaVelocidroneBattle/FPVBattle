using System.Text.RegularExpressions;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Application.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FpvBattle.Web.Controllers.Admin.SupportChat;

public class SupportChatConversationsController : AdminControllerBase
{
    private const int MaxRows = 200;

    private readonly IApplicationDbContext _db;
    private readonly SupportChatService _supportChat;
    private readonly SupportChatSettingsProvider _settings;

    public SupportChatConversationsController(
        IApplicationDbContext db,
        SupportChatService supportChat,
        SupportChatSettingsProvider settings)
    {
        _db = db;
        _supportChat = supportChat;
        _settings = settings;
    }

    public async Task<IActionResult> Index(string? search, CancellationToken ct)
    {
        // The join leaves out conversations of deleted accounts: their text is erased, so there is nothing to read.
        var query =
            from conversation in _db.SupportChatConversations
            join user in _db.Users on conversation.UserId equals user.Id
            select new { Conversation = conversation, User = user };

        if (!string.IsNullOrWhiteSpace(search))
        {
            // SQLite's LIKE ignores case for Latin letters only, and many questions are in Ukrainian.
            var pattern = $"(?i){Regex.Escape(search.Trim())}";

            query = query.Where(x =>
                Regex.IsMatch(x.User.Email!, pattern) ||
                Regex.IsMatch(x.User.Pilot!.Name, pattern) ||
                x.Conversation.Turns.Any(t => Regex.IsMatch(t.Question, pattern) || Regex.IsMatch(t.Answer!, pattern)));
        }

        var totalCount = await query.CountAsync(ct);

        var conversations = await query
            .OrderByDescending(x => x.Conversation.StartedOn)
            .Take(MaxRows)
            .Select(x => new ConversationRow
            {
                Id = x.Conversation.Id,
                StartedOn = x.Conversation.StartedOn,
                UserEmail = x.User.Email ?? string.Empty,
                PilotName = x.User.Pilot != null ? x.User.Pilot.Name : null,
                FirstQuestion = x.Conversation.Turns.OrderBy(t => t.Id).Select(t => t.Question).FirstOrDefault() ?? string.Empty,
                Questions = x.Conversation.Turns.Count,
                Unanswered = x.Conversation.Turns.Count(t => t.Answer == null),
                CostUsd = x.Conversation.Turns.Sum(t => t.CostUsd)
            })
            .ToListAsync(ct);

        return View(new SupportChatConversationsViewModel
        {
            Conversations = conversations,
            Search = search,
            TotalCount = totalCount,
            SpentThisMonthUsd = await _supportChat.SpentThisMonthAsync(ct),
            MonthlyBudgetUsd = (await _settings.GetAsync(ct)).MonthlyBudgetUsd
        });
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var conversation = await _db.SupportChatConversations
            .Include(c => c.Turns)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (conversation is null)
            return NotFound();

        var user = await _db.Users
            .Include(u => u.Pilot)
            .FirstOrDefaultAsync(u => u.Id == conversation.UserId, ct);

        return View(new SupportChatConversationViewModel
        {
            StartedOn = conversation.StartedOn,
            UserEmail = user?.Email,
            PilotName = user?.Pilot?.Name,
            Turns = conversation.Turns.OrderBy(t => t.Id).ToList()
        });
    }
}
