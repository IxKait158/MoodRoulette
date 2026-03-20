using MoodRoulette.Application.Interfaces;
using MoodRoulette.Application.Interfaces.Repositories;
using MoodRoulette.Infrastructure.Data;

namespace MoodRoulette.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public IUserRepository UserRepository { get; } = new UserRepository(dbContext);
    public IActivityRepository ActivityRepository { get; } = new ActivityRepository(dbContext);
    public IMoodRepository MoodRepository { get; } = new MoodRepository(dbContext);
    public IActivityFeedbackRepository ActivityFeedbackRepository { get; } = new ActivityFeedbackRepository(dbContext);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}