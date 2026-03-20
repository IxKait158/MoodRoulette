using AutoMapper;
using MoodRoulette.Application.Commands.Activities.CreateActivity;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Common.Mappings;

public class ActivityMappingProfile : Profile
{
    public ActivityMappingProfile()
    {
        CreateMap<CreateActivityCommand, Activity>()
            .ForMember(dest => dest.MoodActivities, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

        CreateMap<Activity, ActivityDto>()
            .ForMember(dest => dest.MoodIds,
                opt => opt.MapFrom(src => src.MoodActivities.Select(mood => mood.MoodId)))
            .ForMember(dest => dest.MoodNames,
                opt => opt.MapFrom(src => src.MoodActivities.Select(mood => mood.Mood.Name)));

        CreateMap<Activity, ActivityAdminDto>()
            .ForMember(dest => dest.MoodIds,
                opt => opt.MapFrom(src => src.MoodActivities.Select(mood => mood.MoodId)))
            .ForMember(dest => dest.MoodNames,
                opt => opt.MapFrom(src => src.MoodActivities.Select(mood => mood.Mood.Name)))
            .ForMember(dest => dest.LikesCount, opt => opt.Ignore())
            .ForMember(dest => dest.DislikesCount, opt => opt.Ignore());
    }
}