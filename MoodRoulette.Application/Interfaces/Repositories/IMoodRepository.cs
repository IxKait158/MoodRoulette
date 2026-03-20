using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Interfaces.Repositories;

public interface IMoodRepository
{
    Task<Mood?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Mood>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken);
    Task<List<Mood>> GetAllAsync(CancellationToken cancellationToken);

    Task AddAsync(Mood mood, CancellationToken cancellationToken);
}