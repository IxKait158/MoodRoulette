using MediatR;

namespace MoodRoulette.Application.Commands.Feedbacks.ClearAllDislikes;

public record ClearAllDislikesCommand(Guid UserId) : IRequest<Unit>;