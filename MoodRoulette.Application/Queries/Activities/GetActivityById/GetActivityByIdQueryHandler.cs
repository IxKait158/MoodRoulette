using AutoMapper;
using MediatR;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.Queries.Activities.GetActivityById;

public class GetActivityByIdQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetActivityByIdQuery, ActivityAdminDto>
{
    public async Task<ActivityAdminDto> Handle(GetActivityByIdQuery request, CancellationToken cancellationToken)
    {
        var activity = await unitOfWork.ActivityRepository.GetByIdAsync(request.Id, cancellationToken);
        if (activity == null)
            throw new NotFoundException(nameof(activity), request.Id);

        var result = mapper.Map<ActivityAdminDto>(activity);

        var feedbacks =
            await unitOfWork.ActivityFeedbackRepository.GetByActivityIdAsync(activity.Id, cancellationToken);

        if (feedbacks.Count() != 0)
        {
            result.DislikesCount = feedbacks.Count(f => f.Reaction == FeedbackReaction.Dislike);
            result.LikesCount = feedbacks.Count(f => f.Reaction == FeedbackReaction.Like);
        }
        else
        {
            result.DislikesCount = 0;
            result.LikesCount = 0;
        }

        return result;
    }
}