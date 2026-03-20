using MediatR;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Commands.Activities.DeleteActivity;

public class DeleteActivityCommandHandler(
    IUnitOfWork unitOfWork,
    ILogger<DeleteActivityCommandHandler> logger)
    : IRequestHandler<DeleteActivityCommand, Unit>
{
    public async Task<Unit> Handle(DeleteActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await unitOfWork.ActivityRepository.GetByIdAsync(request.Id, cancellationToken);
        if (activity == null)
            throw new NotFoundException(nameof(activity), request.Id);

        await unitOfWork.ActivityRepository.DeleteAsync(request.Id, cancellationToken);

        logger.LogInformation("Activity deleted successfully");
        return Unit.Value;
    }
}