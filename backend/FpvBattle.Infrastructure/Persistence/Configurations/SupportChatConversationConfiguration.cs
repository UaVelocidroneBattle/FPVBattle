using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FpvBattle.Infrastructure.Persistence.Configurations;

public sealed class SupportChatConversationConfiguration : IEntityTypeConfiguration<SupportChatConversation>
{
    public void Configure(EntityTypeBuilder<SupportChatConversation> builder)
    {
        builder.ToTable("SupportChatConversations");
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => new { c.UserId, c.StartedOn });
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Turns)
            .WithOne(t => t.Conversation)
            .HasForeignKey(t => t.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
