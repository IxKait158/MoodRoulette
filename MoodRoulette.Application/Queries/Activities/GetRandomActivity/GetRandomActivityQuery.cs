using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;

namespace MoodRoulette.Application.Queries.Activities.GetRandomActivity;

public record GetRandomActivityQuery(Guid UserId, Guid MoodId) : IRequest<ActivityDto>;