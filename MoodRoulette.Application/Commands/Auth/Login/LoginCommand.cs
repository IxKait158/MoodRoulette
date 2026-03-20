using MediatR;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.User;

namespace MoodRoulette.Application.Commands.Auth.Login;

public record LoginCommand(string Username, string Password) : IRequest<UserDto>;