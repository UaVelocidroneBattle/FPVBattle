using FluentAssertions;
using FpvBattle.Application.Features.SupportChat.Prompt;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatPromptTests
{
    // Roughly 8k tokens: the prompt goes into every request, so it must stay small.
    private const int MaxCharacters = 32_000;

    [Fact]
    public void Instructions_ShouldEndWithTheKnowledgeBase()
    {
        SupportChatPrompt.Instructions.Should().StartWith("You are the support assistant of FPV Battle");
        SupportChatPrompt.Instructions.Should().EndWith(SupportChatPrompt.KnowledgeBase);
    }

    [Fact]
    public void Instructions_ShouldStayWithinTheTokenBudget()
    {
        SupportChatPrompt.Instructions.Length.Should().BeLessThan(MaxCharacters);
    }
}
