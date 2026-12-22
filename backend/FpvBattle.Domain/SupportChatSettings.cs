namespace FpvBattle.Domain;

public class SupportChatSettings
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;
    public bool Enabled { get; set; }
    public string Model { get; set; } = "claude-haiku-5-5";
    public int MessagesPerUserPerDay { get; set; } = 30;
    public int MaxMessageLength { get; set; } = 500;
    public int MaxTurnsPerConversation { get; set; } = 10;
    public int MaxToolCallsPerAnswer { get; set; } = 6;
    public int MaxOutputTokens { get; set; } = 1500;
    public decimal MonthlyBudgetUsd { get; set; } = 10;
    public DateTime UpdatedOn { get; set; }
    public string? UpdatedByUserId { get; set; }
    public virtual ApplicationUser? UpdatedBy { get; set; }
}
