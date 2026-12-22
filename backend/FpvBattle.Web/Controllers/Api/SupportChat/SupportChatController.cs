using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FpvBattle.Web.Controllers.Api.SupportChat;

[ApiController]
[Route("/api/support-chat")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class SupportChatController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SupportChatService _supportChat;

    public SupportChatController(UserManager<ApplicationUser> userManager, SupportChatService supportChat)
    {
        _userManager = userManager;
        _supportChat = supportChat;
    }

    /// <summary>Whether the chat is on, also for visitors, so the site links to it only when it is. A visitor has no questions left.</summary>
    [HttpGet("status")]
    [AllowAnonymous]
    public async Task<ActionResult<SupportChatStatusModel>> Status(CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        var status = await _supportChat.GetStatusAsync(user?.Id, ct);

        return new SupportChatStatusModel
        {
            Enabled = status.Enabled,
            QuestionsLeftToday = status.QuestionsLeftToday,
            MaxQuestionLength = status.MaxQuestionLength
        };
    }

    [HttpPost("ask")]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status200OK)]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType<SupportChatAnswerModel>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<SupportChatAnswerModel>> Ask(AskSupportChatRequest request, CancellationToken ct)
    {
        if (await _userManager.GetUserAsync(User) is not { } user)
            return Unauthorized();

        var outcome = await _supportChat.AskAsync(user.Id, request.ConversationId, request.Question, ct);

        var model = new SupportChatAnswerModel
        {
            ConversationId = outcome.ConversationId,
            Answer = outcome.Answer,
            Refusal = outcome.Refusal,
            QuestionsLeftToday = outcome.QuestionsLeftToday
        };

        return outcome.Refusal is { } refusal ? StatusCode(StatusCodeFor(refusal), model) : model;
    }

    private static int StatusCodeFor(SupportChatRefusal refusal) => refusal switch
    {
        SupportChatRefusal.InvalidQuestion => StatusCodes.Status400BadRequest,
        SupportChatRefusal.ConversationNotFound => StatusCodes.Status404NotFound,
        SupportChatRefusal.ConversationFull => StatusCodes.Status409Conflict,
        SupportChatRefusal.DailyLimitReached => StatusCodes.Status429TooManyRequests,
        SupportChatRefusal.NoAnswer => StatusCodes.Status502BadGateway,
        SupportChatRefusal.Disabled or SupportChatRefusal.BudgetSpent => StatusCodes.Status503ServiceUnavailable,
        _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, null)
    };
}
