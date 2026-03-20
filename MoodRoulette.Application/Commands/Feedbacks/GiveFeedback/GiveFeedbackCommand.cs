using MediatR;
using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.Commands.Feedbacks.GiveFeedback;

public record GiveFeedbackCommand(
    Guid UserId,
    Guid ActivityId,
    FeedbackReaction reaction)
    : IRequest<Unit>;