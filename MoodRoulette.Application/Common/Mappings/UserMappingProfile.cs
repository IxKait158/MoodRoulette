using AutoMapper;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.User;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Common.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserDto>();
    }
}