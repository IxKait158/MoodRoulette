using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Interfaces.Repositories;

public interface IActivityFeedbackRepository
{
    Task AddAsync(UserActivityFeedback feedback, CancellationToken cancellationToken);
    Task DeleteDislikedAsync(Guid userId, CancellationToken cancellationToken);
    Task DeleteByUserIdAndActivityIdAsync(Guid userId, Guid activityId, CancellationToken cancellationToken);

    Task<UserActivityFeedback?> GetByUserAndActivityAsync(Guid userId, Guid activityId, CancellationToken cancellationToken);
    Task<List<UserActivityFeedback>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<UserActivityFeedback>> GetByActivityIdAsync(Guid activityId, CancellationToken cancellationToken);
    Task<List<UserActivityFeedback>> GetLikedByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<UserActivityFeedback>> GetDislikedByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<int> GetLikedCountAsync(Guid userId, CancellationToken cancellationToken);
    Task<int> GetTotalCountAsync(Guid userId, CancellationToken cancellationToken);
    Task<DateTime> GetLastTimeTriedAsync(Guid userId, CancellationToken cancellationToken);
}