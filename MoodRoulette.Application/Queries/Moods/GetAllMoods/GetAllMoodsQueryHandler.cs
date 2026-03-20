using AutoMapper;
using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Mood;
using MoodRoulette.Application.Interfaces;

namespace MoodRoulette.Application.Queries.Moods.GetAllMoods;

public class GetAllMoodsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetAllMoodsQuery, List<MoodDto>>
{
    public async Task<List<MoodDto>> Handle(GetAllMoodsQuery request, CancellationToken cancellationToken)
    {
        var moods = await unitOfWork.MoodRepository.GetAllAsync(cancellationToken);

        return mapper.Map<List<MoodDto>>(moods);
    }
}