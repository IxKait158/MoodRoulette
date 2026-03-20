using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Models.Activity;

public class ActivityHistoryViewModel
{
    public List<ActivityFeedbackItemViewModel> LikedActivities { get; set; } = [];

    public List<ActivityFeedbackItemViewModel> DislikedActivities { get; set; } = [];

    public int TotalActivitiesTried { get; set; }

    public string? FavoriteCategory { get; set; }
}

public class ActivityFeedbackItemViewModel
{
    public Guid ActivityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public FeedbackReaction Reaction { get; set; }
    public DateTime FeedbackDate { get; set; }
}