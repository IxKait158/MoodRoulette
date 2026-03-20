using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.User;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Commands.Auth.Register;

public class RegisterCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IPasswordHasher<User> passwordHasher,
    ILogger<RegisterCommandHandler> logger)
    : IRequestHandler<RegisterCommand, UserDto>
{
    public async Task<UserDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.UserRepository.IsExistByEmailAsync(request.Email, cancellationToken))
            throw new ConflictException("User with specified email already exists");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        await unitOfWork.UserRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("User created a new account successfully");
        return mapper.Map<UserDto>(user);
    }
}