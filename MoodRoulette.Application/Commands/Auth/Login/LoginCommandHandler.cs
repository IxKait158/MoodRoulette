using System.Security.Authentication;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MoodRoulette.Application.Common.Exceptions;
using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.User;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Domain.Entities;

namespace MoodRoulette.Application.Commands.Auth.Login;

public class LoginCommandHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IPasswordHasher<User> passwordHasher,
    ILogger<LoginCommandHandler> logger)
    : IRequestHandler<LoginCommand, UserDto>
{
    public async Task<UserDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.UserRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user == null)
            throw new NotFoundException(nameof(user), request.Username);

        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
        {
            throw new AuthenticationException("Incorrect password");
        }

        logger.LogInformation("User log in account successfully");
        return mapper.Map<UserDto>(user);
    }
}