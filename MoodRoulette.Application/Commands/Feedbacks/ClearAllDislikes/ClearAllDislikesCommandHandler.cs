using MediatR;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Commands.Feedbacks.ClearAllDislikes;

public class ClearAllDislikesCommandHandler(
    IUnitOfWork unitOfWork,
    ILogger<ClearAllDislikesCommandHandler> logger)
    : IRequestHandler<ClearAllDislikesCommand, Unit>
{
    public async Task<Unit> Handle(ClearAllDislikesCommand request, CancellationToken cancellationToken)
    {
        var userDislikes = await unitOfWork.ActivityFeedbackRepository.GetDislikedByUserIdAsync(request.UserId, cancellationToken);
        if (userDislikes.Count != 0)
            await unitOfWork.ActivityFeedbackRepository.DeleteDislikedAsync(request.UserId, cancellationToken);

        logger.LogInformation("All dislikes deleted successfully");
        return Unit.Value;
    }
}