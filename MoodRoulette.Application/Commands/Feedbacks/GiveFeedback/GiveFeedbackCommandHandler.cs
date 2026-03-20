using MediatR;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Commands.Feedbacks.GiveFeedback;

public class GiveFeedbackCommandHandler(
    IUnitOfWork unitOfWork,
    ILogger<GiveFeedbackCommandHandler> logger)
    : IRequestHandler<GiveFeedbackCommand, Unit>
{
    public async Task<Unit> Handle(GiveFeedbackCommand request, CancellationToken cancellationToken)
    {
        var activity = await unitOfWork.ActivityRepository.GetByIdAsync(request.ActivityId, cancellationToken);
        if (activity == null)
            throw new NotFoundException(nameof(activity), request.ActivityId);

        var existingFeedback =
            await unitOfWork.ActivityFeedbackRepository.GetByUserAndActivityAsync(request.UserId,
                request.ActivityId, cancellationToken);

        if (existingFeedback != null)
        {
            existingFeedback.Reaction = request.reaction;
            existingFeedback.CreatedAt = DateTime.UtcNow;
        }
        else
        {
            var feedback = new UserActivityFeedback
            {
                UserId = request.UserId,
                ActivityId = request.ActivityId,
                Reaction = request.reaction,
                CreatedAt = DateTime.UtcNow
            };

            await unitOfWork.ActivityFeedbackRepository.AddAsync(feedback, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Feedback added successfully");
        return Unit.Value;
    }
}