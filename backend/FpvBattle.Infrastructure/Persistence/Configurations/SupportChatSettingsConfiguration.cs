using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FpvBattle.Infrastructure.Persistence.Configurations;

public sealed class SupportChatSettingsConfiguration : IEntityTypeConfiguration<SupportChatSettings>
{
    public void Configure(EntityTypeBuilder<SupportChatSettings> builder)
    {
        builder.ToTable("SupportChatSettings");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Model).HasMaxLength(64);
        builder.Property(s => s.MonthlyBudgetUsd).HasPrecision(10, 2);
        builder.HasOne(s => s.UpdatedBy)
            .WithMany()
            .HasForeignKey(s => s.UpdatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasData(new SupportChatSettings { UpdatedOn = new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc) });
    }
}
