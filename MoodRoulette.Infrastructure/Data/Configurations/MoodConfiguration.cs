using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Infrastructure.Data.Configurations;

public class MoodConfiguration : IEntityTypeConfiguration<Mood>
{
    public void Configure(EntityTypeBuilder<Mood> builder)
    {
        builder.ToTable("Moods");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.Description)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(m => m.Name)
            .IsUnique()
            .HasDatabaseName("IX_Moods_Name");

        builder.HasMany(m => m.MoodActivities)
            .WithOne(ma => ma.Mood)
            .HasForeignKey(ma => ma.MoodId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}