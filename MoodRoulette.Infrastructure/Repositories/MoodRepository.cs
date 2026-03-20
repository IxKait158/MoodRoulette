using Microsoft.EntityFrameworkCore;
using MoodRoulette.Application.Interfaces.Repositories;
using MoodRoulette.Domain.Entities;
using MoodRoulette.Infrastructure.Data;

namespace MoodRoulette.Infrastructure.Repositories;

public class MoodRepository(AppDbContext dbContext) : IMoodRepository
{
    public async Task<Mood?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Moods
            .Where(m => m.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<Mood>> GetByIdsAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        return await dbContext.Moods
            .Where(m => ids.Contains(m.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Mood>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Moods
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Mood mood, CancellationToken cancellationToken)
    {
        await dbContext.Moods
            .AddAsync(mood, cancellationToken);
    }
}