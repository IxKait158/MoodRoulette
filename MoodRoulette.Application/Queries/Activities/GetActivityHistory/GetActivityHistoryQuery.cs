using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;

namespace MoodRoulette.Application.Queries.Activities.GetActivityHistory;

public record GetActivityHistoryQuery(Guid UserId) : IRequest<ActivityHistoryDto>;