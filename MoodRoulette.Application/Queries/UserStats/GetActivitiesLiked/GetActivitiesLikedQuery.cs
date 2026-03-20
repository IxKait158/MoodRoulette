using MediatR;

namespace MoodRoulette.Application.Queries.UserStats.GetActivitiesLiked;

public record GetActivitiesLikedQuery(Guid UserId) : IRequest<int>;