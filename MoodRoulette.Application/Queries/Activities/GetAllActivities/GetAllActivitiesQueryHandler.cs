using AutoMapper;
using MediatR;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.Queries.Activities.GetAllActivities;

public class GetAllActivitiesQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetAllActivitiesQuery, List<ActivityAdminDto>>
{
    public async Task<List<ActivityAdminDto>> Handle(GetAllActivitiesQuery request, CancellationToken cancellationToken)
    {
        var activities = await unitOfWork.ActivityRepository.GetAllAsync(cancellationToken);

        var result = mapper.Map<List<ActivityAdminDto>>(activities);

        for (int i = 0; i < activities.Count; i++)
        {
            var feedbacks =
                await unitOfWork.ActivityFeedbackRepository.GetByActivityIdAsync(activities[i].Id, cancellationToken);

            if (feedbacks.Count != 0)
            {
                result[i].DislikesCount = feedbacks.Count(f => f.Reaction == FeedbackReaction.Dislike);
                result[i].LikesCount = feedbacks.Count(f => f.Reaction == FeedbackReaction.Like);
            }
            else
            {
                result[i].DislikesCount = 0;
                result[i].LikesCount = 0;
            }
        }

        return result;
    }
}