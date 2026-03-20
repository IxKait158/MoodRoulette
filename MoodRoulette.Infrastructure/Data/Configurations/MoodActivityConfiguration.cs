using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Infrastructure.Data.Configurations;

public class MoodActivityConfiguration : IEntityTypeConfiguration<MoodActivity>
{
    public void Configure(EntityTypeBuilder<MoodActivity> builder)
    {
        builder.ToTable("MoodActivities");

        builder.HasKey(ma => new { ma.MoodId, ma.ActivityId });

        builder.HasOne(ma => ma.Mood)
            .WithMany(ma => ma.MoodActivities)
            .HasForeignKey(ma => ma.MoodId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ma => ma.Activity)
            .WithMany(ma => ma.MoodActivities)
            .HasForeignKey(ma => ma.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ma => ma.MoodId)
            .HasDatabaseName("IX_MoodActivities_MoodId");

        builder.HasIndex(ma => ma.ActivityId)
            .HasDatabaseName("IX_MoodActivities_ActivityId");
    }
}