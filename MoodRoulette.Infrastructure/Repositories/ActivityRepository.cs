using Microsoft.EntityFrameworkCore;
using MoodRoulette.Application.Interfaces.Repositories;
using MoodRoulette.Domain.Entities;
using MoodRoulette.Domain.Enums;
using MoodRoulette.Infrastructure.Data;

namespace MoodRoulette.Infrastructure.Repositories;

public class ActivityRepository(AppDbContext dbContext) : IActivityRepository
{
    public async Task<Activity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Activities
            .Where(a => a.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Activity?> GetByIdWithMoodsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Activities
            .Include(a => a.MoodActivities)
            .ThenInclude(ma => ma.Mood)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<List<Activity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Activities
            .Include(a => a.MoodActivities)
            .ThenInclude(ma => ma.Mood)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Activity activity, CancellationToken cancellationToken)
    {
        await dbContext.Activities
            .AddAsync(activity, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await dbContext.Activities
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<Activity?> GetRandomByMoodExcludingDislikedAsync(Guid userId, Guid moodId, CancellationToken cancellationToken)
    {
        var dislikedIds = await dbContext.UserActivityFeedbacks
            .Where(f => f.UserId == userId && f.Reaction == FeedbackReaction.Dislike)
            .Select(f => f.ActivityId)
            .ToListAsync(cancellationToken);

        var availableActivities = await dbContext.Activities
            .Include(a => a.MoodActivities)
            .Where(a => a.MoodActivities.Any(ma => ma.MoodId == moodId))
            .Where(a => !dislikedIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        if (availableActivities.Count <= 0)
            return null;

        var random = new Random();
        var randomIndex = random.Next(0, availableActivities.Count);

        return availableActivities[randomIndex];
    }
}