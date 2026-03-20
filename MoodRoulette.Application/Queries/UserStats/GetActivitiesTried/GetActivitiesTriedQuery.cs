using MediatR;

namespace MoodRoulette.Application.Queries.UserStats.GetActivitiesTried;

public record GetActivitiesTriedQuery(Guid UserId) : IRequest<int>;