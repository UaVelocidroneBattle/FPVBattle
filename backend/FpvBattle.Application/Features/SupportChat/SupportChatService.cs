using FpvBattle.Application.Features.SupportChat.Prompt;
using FpvBattle.Application.Persistence;
using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;

namespace FpvBattle.Application.Features.SupportChat;

public class SupportChatService
{
    private static readonly TimeSpan AnswerTimeout = TimeSpan.FromSeconds(45);

    // Checking the limits and storing the question is one step, or parallel questions would all pass the checks.
    // The app runs as a single process, so an in-process lock is enough.
    private static readonly SemaphoreSlim AdmissionGate = new(1, 1);

    private readonly IApplicationDbContext _db;
    private readonly SupportChatSettingsProvider _settings;
    private readonly ISupportChatModelClient _model;
    private readonly ISupportChatToolboxFactory _toolboxes;

    public SupportChatService(
        IApplicationDbContext db,
        SupportChatSettingsProvider settings,
        ISupportChatModelClient model,
        ISupportChatToolboxFactory toolboxes)
    {
        _db = db;
        _settings = settings;
        _model = model;
        _toolboxes = toolboxes;
    }

    public async Task<SupportChatStatus> GetStatusAsync(string? userId, CancellationToken ct)
    {
        var settings = await _settings.GetAsync(ct);
        var questionsLeft = userId is null ? 0 : await QuestionsLeftTodayAsync(userId, settings, DateTime.UtcNow, ct);

        return new SupportChatStatus(settings.Enabled, questionsLeft, settings.MaxMessageLength);
    }

    public async Task<SupportChatOutcome> AskAsync(string userId, Guid? conversationId, string question, CancellationToken ct)
    {
        var settings = await _settings.GetAsync(ct);
        Admission admission;

        await AdmissionGate.WaitAsync(ct);
        try
        {
            admission = await AdmitAsync(userId, conversationId, question.Trim(), settings, ct);
        }
        finally
        {
            AdmissionGate.Release();
        }

        if (admission.Turn is not { } turn)
            return admission.Outcome;

        return await AnswerAsync(turn, userId, settings) is { } answer
            ? SupportChatOutcome.Answered(turn.Conversation.Id, answer, admission.Outcome.QuestionsLeftToday)
            : admission.Outcome;
    }

    // Call before deleting the account. The turns stay with their cost, or the month's recorded spend would drop.
    // Whatever is asked after this is deleted together with the account.
    public async Task EraseConversationsAsync(string userId)
    {
        await AdmissionGate.WaitAsync();
        try
        {
            var conversations = _db.SupportChatConversations.Where(c => c.UserId == userId);
            var ids = await conversations.Select(c => c.Id).ToListAsync();

            // Detached first, so an answer still being written can't put its text back.
            await conversations.ExecuteUpdateAsync(conversation => conversation.SetProperty(c => c.UserId, (string?)null));
            await _db.SupportChatTurns.Where(t => ids.Contains(t.ConversationId)).ExecuteUpdateAsync(turn => turn
                .SetProperty(t => t.Question, string.Empty)
                .SetProperty(t => t.Answer, (string?)null)
                .SetProperty(t => t.ToolCalls, (string?)null));
        }
        finally
        {
            AdmissionGate.Release();
        }
    }

    private async Task<Admission> AdmitAsync(
        string userId,
        Guid? conversationId,
        string question,
        SupportChatSettings settings,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var questionsLeft = await QuestionsLeftTodayAsync(userId, settings, now, ct);

        if (!settings.Enabled)
            return Refuse(SupportChatRefusal.Disabled);

        if (question.Length == 0 || question.Length > settings.MaxMessageLength)
            return Refuse(SupportChatRefusal.InvalidQuestion);

        if (questionsLeft == 0)
            return Refuse(SupportChatRefusal.DailyLimitReached);

        if (await SpentThisMonthAsync(ct) >= settings.MonthlyBudgetUsd)
            return Refuse(SupportChatRefusal.BudgetSpent);

        var conversation = conversationId is { } id
            ? await _db.SupportChatConversations.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId, ct)
            : StartConversation(userId, now);

        if (conversation is null)
            return Refuse(SupportChatRefusal.ConversationNotFound);

        if (conversation.Turns.Count >= settings.MaxTurnsPerConversation)
            return Refuse(SupportChatRefusal.ConversationFull, conversation.Id);

        var turn = new SupportChatTurn { AskedOn = now, Question = question, Model = settings.Model };
        conversation.Turns.Add(turn);
        await _db.SaveChangesAsync(ct);

        return new Admission(turn, SupportChatOutcome.Refused(SupportChatRefusal.NoAnswer, questionsLeft - 1, conversation.Id));

        Admission Refuse(SupportChatRefusal refusal, Guid? conversation = null) =>
            new(null, SupportChatOutcome.Refused(refusal, questionsLeft, conversation));
    }

    // Doesn't stop when the user disconnects: the tokens are paid for either way, so their cost has to be stored.
    private async Task<string?> AnswerAsync(SupportChatTurn turn, string userId, SupportChatSettings settings)
    {
        var model = SupportChatModels.Find(settings.Model)
            ?? throw new InvalidOperationException($"Support chat model '{settings.Model}' is not supported");

        var request = new SupportChatModelRequest(
            model.Id,
            settings.MaxOutputTokens,
            settings.MaxToolCallsPerAnswer,
            SupportChatPrompt.Instructions,
            $"Current time: {turn.AskedOn:yyyy-MM-dd HH:mm} UTC.",
            EarlierExchanges(turn),
            turn.Question,
            _toolboxes.CreateFor(userId));

        using var timeout = new CancellationTokenSource(AnswerTimeout);
        var reply = await _model.ReplyAsync(request, timeout.Token);

        var toolCalls = reply.ToolCalls.Count == 0 ? null : string.Join('\n', reply.ToolCalls);

        var stored = _db.SupportChatTurns.Where(t => t.Id == turn.Id);

        await stored.ExecuteUpdateAsync(update => update
            .SetProperty(t => t.InputTokens, (int)reply.Usage.InputTokens)
            .SetProperty(t => t.OutputTokens, (int)reply.Usage.OutputTokens)
            .SetProperty(t => t.CacheReadTokens, (int)reply.Usage.CacheReadTokens)
            .SetProperty(t => t.CacheWriteTokens, (int)reply.Usage.CacheWriteTokens)
            .SetProperty(t => t.CostUsd, model.CostOf(reply.Usage)));

        // The account can be deleted while the model answers: then only the cost is stored.
        await stored.Where(t => t.Conversation.UserId != null).ExecuteUpdateAsync(update => update
            .SetProperty(t => t.Answer, reply.Answer)
            .SetProperty(t => t.ToolCalls, toolCalls));

        return reply.Answer;
    }

    private SupportChatConversation StartConversation(string userId, DateTime now)
    {
        var conversation = new SupportChatConversation { UserId = userId, StartedOn = now };
        _db.SupportChatConversations.Add(conversation);
        return conversation;
    }

    private static List<SupportChatExchange> EarlierExchanges(SupportChatTurn current) =>
        current.Conversation.Turns
            .Where(turn => turn.Answer is not null)
            .OrderBy(turn => turn.AskedOn)
            .Select(turn => new SupportChatExchange(turn.Question, turn.Answer!))
            .ToList();

    private async Task<int> QuestionsLeftTodayAsync(string userId, SupportChatSettings settings, DateTime now, CancellationToken ct)
    {
        var askedToday = await _db.SupportChatTurns.AskedBy(userId).AskedSince(now.Date).CountAsync(ct);
        return Math.Max(0, settings.MessagesPerUserPerDay - askedToday);
    }

    public Task<decimal> SpentThisMonthAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        return _db.SupportChatTurns.AskedSince(monthStart).SumAsync(turn => turn.CostUsd, ct);
    }

    // An admitted question carries the outcome it gets when no answer comes back.
    private sealed record Admission(SupportChatTurn? Turn, SupportChatOutcome Outcome);
}
