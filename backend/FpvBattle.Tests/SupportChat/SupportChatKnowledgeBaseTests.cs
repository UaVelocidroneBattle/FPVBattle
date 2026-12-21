using FluentAssertions;
using FpvBattle.Application.Features.SupportChat.KnowledgeBase;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatKnowledgeBaseTests
{
    // Roughly 8k tokens: the knowledge base goes into every request, so it must stay small.
    private const int MaxCharacters = 32_000;

    [Fact]
    public void Text_ShouldLoadTheEmbeddedKnowledgeBase()
    {
        SupportChatKnowledgeBase.Text.Should().StartWith("# FPV Battle knowledge base");
    }

    [Fact]
    public void Text_ShouldStayWithinTheTokenBudget()
    {
        SupportChatKnowledgeBase.Text.Length.Should().BeLessThan(MaxCharacters);
    }
}
