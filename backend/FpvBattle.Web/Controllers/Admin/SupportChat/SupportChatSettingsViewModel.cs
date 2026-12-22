using System.ComponentModel.DataAnnotations;
using FpvBattle.Domain;

namespace FpvBattle.Web.Controllers.Admin.SupportChat;

public class SupportChatSettingsViewModel
{
    public bool Enabled { get; set; }

    [Required]
    public string Model { get; set; } = string.Empty;

    [Display(Name = "Messages per user per day"), Range(1, 500)]
    public int MessagesPerUserPerDay { get; set; }

    [Display(Name = "Max message length"), Range(50, 4000)]
    public int MaxMessageLength { get; set; }

    [Display(Name = "Max turns per conversation"), Range(1, 50)]
    public int MaxTurnsPerConversation { get; set; }

    [Display(Name = "Max tool calls per answer"), Range(0, 10)]
    public int MaxToolCallsPerAnswer { get; set; }

    [Display(Name = "Max output tokens"), Range(100, 4000)]
    public int MaxOutputTokens { get; set; }

    [Display(Name = "Monthly budget, USD"), Range(0, 1000)]
    public decimal MonthlyBudgetUsd { get; set; }

    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public static SupportChatSettingsViewModel From(SupportChatSettings settings, string? updatedBy) => new()
    {
        Enabled = settings.Enabled,
        Model = settings.Model,
        MessagesPerUserPerDay = settings.MessagesPerUserPerDay,
        MaxMessageLength = settings.MaxMessageLength,
        MaxTurnsPerConversation = settings.MaxTurnsPerConversation,
        MaxToolCallsPerAnswer = settings.MaxToolCallsPerAnswer,
        MaxOutputTokens = settings.MaxOutputTokens,
        MonthlyBudgetUsd = settings.MonthlyBudgetUsd,
        UpdatedOn = settings.UpdatedByUserId is null ? null : settings.UpdatedOn,
        UpdatedBy = updatedBy
    };

    public void ApplyTo(SupportChatSettings settings)
    {
        settings.Enabled = Enabled;
        settings.Model = Model;
        settings.MessagesPerUserPerDay = MessagesPerUserPerDay;
        settings.MaxMessageLength = MaxMessageLength;
        settings.MaxTurnsPerConversation = MaxTurnsPerConversation;
        settings.MaxToolCallsPerAnswer = MaxToolCallsPerAnswer;
        settings.MaxOutputTokens = MaxOutputTokens;
        settings.MonthlyBudgetUsd = MonthlyBudgetUsd;
    }
}
