using MediatR;
using MoodRoulette.Application.DTOs.Activity;

namespace MoodRoulette.Application.Queries.Activities.GetAllActivities;

public record GetAllActivitiesQuery() : IRequest<List<ActivityAdminDto>>;