using AutoMapper;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Mood;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Common.Mappings;

public class MoodMappingProfile : Profile
{
    public MoodMappingProfile()
    {
        CreateMap<Mood, MoodDto>();
    }
}