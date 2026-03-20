using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Application.DTOs.Activity;

public class ActivityFeedbackDto
{
    public Guid ActivityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ActivityCategory Category { get; set; }
    public int DurationMinutes { get; set; }
    public FeedbackReaction Reaction { get; set; }
    public DateTime FeedbackDate { get; set; }
}