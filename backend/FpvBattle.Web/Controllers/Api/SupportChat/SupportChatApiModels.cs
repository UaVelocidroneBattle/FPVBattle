using System.ComponentModel.DataAnnotations;
using FpvBattle.Application.Features.SupportChat;

namespace FpvBattle.Web.Controllers.Api.SupportChat;

public class AskSupportChatRequest
{
    public Guid? ConversationId { get; set; }

    [Required(AllowEmptyStrings = true)]
    public string Question { get; set; } = string.Empty;
}

public class SupportChatAnswerModel
{
    public Guid? ConversationId { get; set; }
    public string? Answer { get; set; }
    public SupportChatRefusal? Refusal { get; set; }
    public required int QuestionsLeftToday { get; set; }
}

public class SupportChatStatusModel
{
    public required bool Enabled { get; set; }
    public required int QuestionsLeftToday { get; set; }
    public required int MaxQuestionLength { get; set; }
}
