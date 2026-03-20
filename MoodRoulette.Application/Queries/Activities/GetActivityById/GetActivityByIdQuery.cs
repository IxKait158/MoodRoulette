using MediatR;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Queries.Activities.GetActivityById;

public record GetActivityByIdQuery(Guid Id) : IRequest<ActivityAdminDto>;