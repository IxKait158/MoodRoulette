using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Commands.Activities.CreateActivity;

public class CreateActivityCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<CreateActivityCommandHandler> logger)
    : IRequestHandler<CreateActivityCommand, Guid>
{
    public async Task<Guid> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
    {
        var existingMoods = await unitOfWork.MoodRepository
            .GetByIdsAsync(request.MoodIds, cancellationToken);

        if (existingMoods.Count != request.MoodIds.Count)
            throw new InvalidMoodException("One or more mood IDs are invalid");

        var activity = mapper.Map<Activity>(request);
        activity.MoodActivities = request.MoodIds.Select(mId => new MoodActivity
        {
            MoodId = mId
        }).ToList();

        await unitOfWork.ActivityRepository.AddAsync(activity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Activity created successfully");
        return activity.Id;
    }
}