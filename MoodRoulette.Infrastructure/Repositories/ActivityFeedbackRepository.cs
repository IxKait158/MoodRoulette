using Microsoft.EntityFrameworkCore;
using MoodRoulette.Application.Interfaces.Repositories;
using MoodRoulette.Domain.Entities;
using MoodRoulette.Domain.Enums;
using MoodRoulette.Infrastructure.Data;

namespace MoodRoulette.Infrastructure.Repositories;

public class ActivityFeedbackRepository(AppDbContext dbContext) : IActivityFeedbackRepository
{
    public async Task AddAsync(UserActivityFeedback feedback, CancellationToken cancellationToken)
    {
        await dbContext.UserActivityFeedbacks
            .AddAsync(feedback, cancellationToken);
    }

    public async Task DeleteDislikedAsync(Guid userId, CancellationToken cancellationToken)
    {
        await dbContext.UserActivityFeedbacks
            .Where(f => f.UserId == userId && f.Reaction == FeedbackReaction.Dislike)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task DeleteByUserIdAndActivityIdAsync(Guid userId, Guid activityId, CancellationToken cancellationToken)
    {
        await dbContext.UserActivityFeedbacks
            .Where(f => f.UserId == userId && f.ActivityId == activityId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<UserActivityFeedback?> GetByUserAndActivityAsync(Guid userId, Guid activityId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .FirstOrDefaultAsync(f => f.ActivityId ==  activityId && f.UserId == userId, cancellationToken);
    }

    public async Task<List<UserActivityFeedback>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .Include(f => f.Activity)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<UserActivityFeedback>> GetByActivityIdAsync(Guid activityId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .Include(f => f.Activity)
            .Where(f => f.Id == activityId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<UserActivityFeedback>> GetDislikedByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .Include(f => f.Activity)
            .Where(f => f.UserId == userId && f.Reaction == FeedbackReaction.Dislike)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<UserActivityFeedback>> GetLikedByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .Include(f => f.Activity)
            .Where(f => f.UserId == userId && f.Reaction == FeedbackReaction.Like)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetLikedCountAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .AsNoTracking()
            .CountAsync(u => u.UserId == userId && u.Reaction == FeedbackReaction.Like, cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .Select(f => f.ActivityId)
            .Distinct()
            .CountAsync(cancellationToken);
    }

    public async Task<DateTime> GetLastTimeTriedAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.UserActivityFeedbacks
            .AsNoTracking()
            .Where(u => u.UserId == userId)
            .OrderBy(u => u.CreatedAt)
            .Select(u => u.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}