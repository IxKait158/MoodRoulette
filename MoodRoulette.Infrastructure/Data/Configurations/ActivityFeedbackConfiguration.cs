using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Infrastructure.Data.Configurations;

public class ActivityFeedbackConfiguration : IEntityTypeConfiguration<UserActivityFeedback>
{
    public void Configure(EntityTypeBuilder<UserActivityFeedback> builder)
    {
        builder.ToTable("UserActivityFeedbacks");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Reaction)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        builder.HasIndex(f => new { f.UserId, f.ActivityId })
            .IsUnique()
            .HasDatabaseName("IX_UserActivityFeedbacks_UserId_ActivityId");

        builder.HasOne(f => f.User)
            .WithMany(u => u.Feedbacks)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.Activity)
            .WithMany(a => a.Feedbacks)
            .HasForeignKey(f => f.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}