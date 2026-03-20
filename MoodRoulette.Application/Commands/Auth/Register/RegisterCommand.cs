using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.User;

namespace MoodRoulette.Application.Commands.Auth.Register;

public record RegisterCommand(string Username, string Email, string Password) : IRequest<UserDto>;