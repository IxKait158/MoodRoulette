using MoodRoulette.Application.DTOs;
using MoodRoulette.Application.DTOs.Activity;
using MoodRoulette.Application.DTOs.Mood;

namespace MoodRoulette.Models.Activity;

public class RandomActivityViewModel
{
    public ActivityDto? Activity { get; set; }

    public List<MoodDto> AvailableMoods { get; set; } = [];

    public Guid SelectedMoodId { get; set; }

    public string? SelectedMoodName { get; set; }

    public string? NoActivitiesMessage { get; set; }

    public bool HasActivity => Activity != null;

    public string ActivityCategoryClass => Activity?.Category.ToString().ToLower() ?? string.Empty;

    public string DurationText => Activity != null
        ? $"{Activity.DurationMinutes} min"
        : string.Empty;
}