using MediatR;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Commands.Feedbacks.RemoveFeedback;

public class RemoveFeedbackCommandHandler(
    IUnitOfWork unitOfWork,
    ILogger<RemoveFeedbackCommandHandler> logger)
    : IRequestHandler<RemoveFeedbackCommand, Unit>
{
    public async Task<Unit> Handle(RemoveFeedbackCommand request, CancellationToken cancellationToken)
    {
        var activity = await unitOfWork.ActivityRepository.GetByIdAsync(request.ActivityId, cancellationToken);
        if (activity == null)
            throw new NotFoundException(nameof(activity), request.ActivityId);

        var existingFeedback =
            await unitOfWork.ActivityFeedbackRepository.GetByUserAndActivityAsync(request.UserId,
                request.ActivityId, cancellationToken);
        if (existingFeedback == null)
            throw new NotFoundException("Feedback not found");

        await unitOfWork.ActivityFeedbackRepository.DeleteByUserIdAndActivityIdAsync(request.UserId, request.ActivityId,
            cancellationToken);

        logger.LogInformation("Feedback removed successfully");
        return Unit.Value;
    }
}