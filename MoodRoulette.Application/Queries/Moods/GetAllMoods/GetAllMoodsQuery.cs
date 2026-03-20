using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Mood;

namespace MoodRoulette.Application.Queries.Moods.GetAllMoods;

public record GetAllMoodsQuery : IRequest<List<MoodDto>>;