using MediatR;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Queries.UserStats.GetActivitiesTried;

public class GetActivitiesTriedQueryHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetActivitiesTriedQuery, int>
{
    public async Task<int> Handle(GetActivitiesTriedQuery request, CancellationToken cancellationToken)
    {
        var triedActivities = await unitOfWork.ActivityFeedbackRepository.GetTotalCountAsync(request.UserId, cancellationToken);
        return triedActivities;
    }
}