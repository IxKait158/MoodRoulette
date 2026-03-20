using MediatR;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Queries.UserStats.GetActivitiesLiked;

public class GetActivitiesLikedQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetActivitiesLikedQuery, int>
{
    public async Task<int> Handle(GetActivitiesLikedQuery request, CancellationToken cancellationToken)
    {
        var likedActivities = await unitOfWork.ActivityFeedbackRepository.GetLikedCountAsync(request.UserId, cancellationToken);
        return likedActivities;
    }
}