using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserActivityFeedback> Feedbacks { get; set; } = [];
}
