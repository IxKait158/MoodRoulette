using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.DTOs.Activity;

public class ActivityAdminDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ActivityCategory Category { get; set; }

    public int DurationMinutes { get; set; }

    public List<Guid> MoodIds { get; set; } = [];
    public List<string> MoodNames { get; set; } = [];

    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }
}