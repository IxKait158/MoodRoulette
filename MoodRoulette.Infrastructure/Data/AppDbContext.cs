using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Mood> Moods => Set<Mood>();
    public DbSet<MoodActivity> MoodActivities => Set<MoodActivity>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserActivityFeedback> UserActivityFeedbacks => Set<UserActivityFeedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}