using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FpvBattle.Infrastructure.Persistence.Configurations;

public sealed class SupportChatTurnConfiguration : IEntityTypeConfiguration<SupportChatTurn>
{
    public void Configure(EntityTypeBuilder<SupportChatTurn> builder)
    {
        builder.ToTable("SupportChatTurns");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Model).HasMaxLength(64);
        builder.Property(t => t.CostUsd).HasPrecision(10, 6);
        builder.HasIndex(t => t.AskedOn);
    }
}
