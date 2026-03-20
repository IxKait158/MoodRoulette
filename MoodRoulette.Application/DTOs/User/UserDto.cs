using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.DTOs.User;

public record UserDto
{
    public Guid Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public UserRole Role { get; set; }
}