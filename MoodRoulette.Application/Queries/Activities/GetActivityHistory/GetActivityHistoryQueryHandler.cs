using AutoMapper;
using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Queries.Activities.GetActivityHistory;

public class GetActivityHistoryQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetActivityHistoryQuery, ActivityHistoryDto>
{
    public async Task<ActivityHistoryDto> Handle(GetActivityHistoryQuery request, CancellationToken cancellationToken)
    {
        var likedActivities = mapper.Map<List<ActivityFeedbackDto>>(await unitOfWork.ActivityFeedbackRepository.GetLikedByUserIdAsync(request.UserId, cancellationToken));

        var dislikedActivities = mapper.Map<List<ActivityFeedbackDto>>(await unitOfWork.ActivityFeedbackRepository.GetDislikedByUserIdAsync(request.UserId, cancellationToken));

        var totalActivitiesTried = await unitOfWork.ActivityFeedbackRepository.GetTotalCountAsync(request.UserId, cancellationToken);

        var favouriteCategory = likedActivities
            .GroupBy(a => a.Category)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()
            ?.Key.ToString();

        return new ActivityHistoryDto
        {
            LikedActivities = likedActivities,
            DislikedActivities = dislikedActivities,
            TotalActivitiesTried = totalActivitiesTried,
            FavoriteCategory = favouriteCategory
        };
    }
}