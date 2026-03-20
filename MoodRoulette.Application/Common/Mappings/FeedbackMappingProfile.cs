using AutoMapper;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Common.Mappings;

public class FeedbackMappingProfile : Profile
{
    public FeedbackMappingProfile()
    {
        CreateMap<UserActivityFeedback, ActivityFeedbackDto>()
            .ForMember(dest => dest.ActivityId, opt =>
                opt.MapFrom(src => src.Activity.Id))
            .ForMember(dest => dest.Title, opt =>
                opt.MapFrom(src => src.Activity.Title))
            .ForMember(dest => dest.Description, opt =>
                opt.MapFrom(src => src.Activity.Description))
            .ForMember(dest => dest.Category, opt =>
                opt.MapFrom(src => src.Activity.Category))
            .ForMember(dest => dest.DurationMinutes, opt =>
                opt.MapFrom(src => src.Activity.DurationMinutes))
            .ForMember(dest => dest.FeedbackDate, opt =>
                opt.MapFrom(src => src.CreatedAt));
    }
}