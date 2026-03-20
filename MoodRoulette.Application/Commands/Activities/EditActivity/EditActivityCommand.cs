using MediatR;
using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.Commands.Activities.EditActivity;

public record EditActivityCommand(
    Guid Id,
    string Title,
    string Description,
    ActivityCategory Category,
    int DurationMinutes,
    List<Guid> MoodIds)
    : IRequest<Unit>;