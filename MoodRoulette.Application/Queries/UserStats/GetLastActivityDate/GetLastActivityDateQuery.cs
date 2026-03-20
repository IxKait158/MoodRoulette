using MediatR;

namespace MoodRoulette.Application.Queries.UserStats.GetLastActivityDate;

public record GetLastActivityDateQuery(Guid UserId) : IRequest<string>;