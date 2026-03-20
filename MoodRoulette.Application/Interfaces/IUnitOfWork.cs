using MoodRoulette.Application.Interfaces.Repositories;

namespace MoodRoulette.Application.Interfaces;

public interface IUnitOfWork
{
    IUserRepository UserRepository { get; }
    IActivityRepository ActivityRepository { get; }
    IMoodRepository MoodRepository { get; }
    IActivityFeedbackRepository ActivityFeedbackRepository { get; }

    Task SaveChangesAsync(CancellationToken cancellationToken);
}