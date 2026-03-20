using MediatR;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Commands.Activities.EditActivity;

public class EditActivityCommandHandler(
    IUnitOfWork unitOfWork,
    ILogger<EditActivityCommandHandler> logger)
    : IRequestHandler<EditActivityCommand, Unit>
{
    public async Task<Unit> Handle(EditActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await unitOfWork.ActivityRepository.GetByIdAsync(request.Id, cancellationToken);
        if (activity == null)
            throw new NotFoundException(nameof(activity), request.Id);

        activity.Id = request.Id;
        activity.Title = request.Title;
        activity.Description = request.Description;
        activity.Category = request.Category;
        activity.DurationMinutes = request.DurationMinutes;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Activity edited successfully");
        return Unit.Value;
    }
}