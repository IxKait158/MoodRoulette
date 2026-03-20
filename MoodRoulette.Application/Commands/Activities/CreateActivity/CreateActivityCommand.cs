using MediatR;
using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.Commands.Activities.CreateActivity;

public record CreateActivityCommand(
    string Title,
    string Description,
    ActivityCategory Category,
    int DurationMinutes,
    List<Guid> MoodIds)
    : IRequest<Guid>;