using FpvBattle.Domain;

namespace FpvBattle.Application.Features.SupportChat;

public static class SupportChatTurnQueries
{
    extension(IQueryable<SupportChatTurn> turns)
    {
        public IQueryable<SupportChatTurn> AskedBy(string userId) =>
            turns.Where(t => t.Conversation.UserId == userId);

        public IQueryable<SupportChatTurn> AskedSince(DateTime since) =>
            turns.Where(t => t.AskedOn >= since);
    }
}
