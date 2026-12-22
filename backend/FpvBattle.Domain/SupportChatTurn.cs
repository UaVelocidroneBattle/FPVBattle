namespace FpvBattle.Domain;

public class SupportChatTurn
{
    public int Id { get; set; }
    public Guid ConversationId { get; set; }
    public virtual SupportChatConversation Conversation { get; set; } = null!;
    public DateTime AskedOn { get; set; }
    public string Question { get; set; } = string.Empty;
    public string? Answer { get; set; }
    public string Model { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int CacheReadTokens { get; set; }
    public int CacheWriteTokens { get; set; }
    public decimal CostUsd { get; set; }
    public string? ToolCalls { get; set; }
}
