namespace MoodRoulette.Application.DTOs.Activity;

public class ActivityHistoryDto
{
    public List<ActivityFeedbackDto> LikedActivities { get; set; } = new();
    public List<ActivityFeedbackDto> DislikedActivities { get; set; } = new();
    public int TotalActivitiesTried { get; set; }
    public string? FavoriteCategory { get; set; }
}