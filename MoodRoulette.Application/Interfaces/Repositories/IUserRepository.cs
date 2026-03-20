using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken cancellationToken);

    Task<bool> IsExistByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> IsExistByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
}