namespace FpvBattle.Infrastructure.Anthropic;

public class AnthropicOptions
{
    public const string SectionName = "Anthropic";

    public string ApiKey { get; set; } = string.Empty;
}
