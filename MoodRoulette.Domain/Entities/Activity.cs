using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Domain.Entities;

public class Activity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ActivityCategory Category { get; set; }

    public int DurationMinutes { get; set; }

    public ICollection<MoodActivity> MoodActivities { get; set; } = [];
    public ICollection<UserActivityFeedback> Feedbacks { get; set; } = [];
}