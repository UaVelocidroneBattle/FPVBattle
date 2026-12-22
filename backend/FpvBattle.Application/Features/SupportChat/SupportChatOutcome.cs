using System.Text.Json.Serialization;

namespace FpvBattle.Application.Features.SupportChat;

[JsonConverter(typeof(JsonStringEnumConverter<SupportChatRefusal>))]
public enum SupportChatRefusal
{
    Disabled,
    InvalidQuestion,
    DailyLimitReached,
    BudgetSpent,
    ConversationNotFound,
    ConversationFull,
    NoAnswer
}

public sealed record SupportChatOutcome(Guid? ConversationId, string? Answer, SupportChatRefusal? Refusal, int QuestionsLeftToday)
{
    public static SupportChatOutcome Answered(Guid conversationId, string answer, int questionsLeftToday) =>
        new(conversationId, answer, null, questionsLeftToday);

    public static SupportChatOutcome Refused(SupportChatRefusal refusal, int questionsLeftToday, Guid? conversationId = null) =>
        new(conversationId, null, refusal, questionsLeftToday);
}

public sealed record SupportChatStatus(bool Enabled, int QuestionsLeftToday, int MaxQuestionLength);
