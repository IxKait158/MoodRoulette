using AutoMapper;
using MediatR;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Queries.Activities.GetRandomActivity;

public class GetRandomActivityQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetRandomActivityQuery, ActivityDto>
{
    public async Task<ActivityDto> Handle(GetRandomActivityQuery request, CancellationToken cancellationToken)
    {
        var mood = await unitOfWork.MoodRepository.GetByIdAsync(request.MoodId, cancellationToken);
        if (mood == null)
            throw new NotFoundException(nameof(mood), request.MoodId);

        var activity = await unitOfWork.ActivityRepository
            .GetRandomByMoodExcludingDislikedAsync(request.UserId, request.MoodId, cancellationToken);

        if (activity == null)
            throw new NotFoundException("No activity with this mood was found that wasn't disliked");

        return mapper.Map<ActivityDto>(activity);
    }
}