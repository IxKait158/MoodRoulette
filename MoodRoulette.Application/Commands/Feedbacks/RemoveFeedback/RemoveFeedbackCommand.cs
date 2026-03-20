using MediatR;

namespace MoodRoulette.Application.Commands.Feedbacks.RemoveFeedback;

public record RemoveFeedbackCommand(Guid UserId, Guid ActivityId) : IRequest<Unit>;