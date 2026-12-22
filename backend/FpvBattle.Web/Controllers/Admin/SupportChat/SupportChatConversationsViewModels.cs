using FpvBattle.Domain;

namespace FpvBattle.Web.Controllers.Admin.SupportChat;

public class SupportChatConversationsViewModel
{
    public required List<ConversationRow> Conversations { get; init; }
    public string? Search { get; init; }
    public int TotalCount { get; init; }
    public decimal SpentThisMonthUsd { get; init; }
    public decimal MonthlyBudgetUsd { get; init; }

    public bool IsTruncated => TotalCount > Conversations.Count;
}

public class ConversationRow
{
    public Guid Id { get; init; }
    public DateTime StartedOn { get; init; }
    public string UserEmail { get; init; } = string.Empty;
    public string? PilotName { get; init; }
    public string FirstQuestion { get; init; } = string.Empty;
    public int Questions { get; init; }
    public int Unanswered { get; init; }
    public decimal CostUsd { get; init; }
}

public class SupportChatConversationViewModel
{
    public DateTime StartedOn { get; init; }
    public string? UserEmail { get; init; }
    public string? PilotName { get; init; }
    public required List<SupportChatTurn> Turns { get; init; }

    public decimal CostUsd => Turns.Sum(turn => turn.CostUsd);
}
