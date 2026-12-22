namespace FpvBattle.Domain;

public class SupportChatConversation
{
    public Guid Id { get; set; }
    public string? UserId { get; set; }
    public DateTime StartedOn { get; set; }
    public virtual List<SupportChatTurn> Turns { get; set; } = [];
}
