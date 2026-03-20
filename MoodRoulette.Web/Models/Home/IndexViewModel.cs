using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Mood;

namespace MoodRoulette.Models.Home;

public class IndexViewModel
{
    public List<MoodDto> Moods { get; set; } = [];
    public string WelcomeMessage { get; set; } = "How are you feeling today?";
    public UserStatsViewModel? UserStats { get; set; }
}

public class UserStatsViewModel
{
    public int TotalActivitiesTried { get; set; }
    public int ActivitiesLiked { get; set; }
    public string? LastActivityDate { get; set; }
}