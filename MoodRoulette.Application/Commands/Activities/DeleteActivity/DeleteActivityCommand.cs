using MediatR;

namespace MoodRoulette.Application.Commands.Activities.DeleteActivity;

public record DeleteActivityCommand(Guid Id) : IRequest<Unit>;