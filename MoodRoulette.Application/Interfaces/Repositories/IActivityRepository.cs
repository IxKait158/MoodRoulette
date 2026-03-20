using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Interfaces.Repositories;

public interface IActivityRepository
{
    Task<Activity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Activity?> GetByIdWithMoodsAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Activity>> GetAllAsync(CancellationToken cancellationToken);

    Task AddAsync(Activity activity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);

    Task<Activity?> GetRandomByMoodExcludingDislikedAsync(Guid userId, Guid moodId, CancellationToken cancellationToken);
}