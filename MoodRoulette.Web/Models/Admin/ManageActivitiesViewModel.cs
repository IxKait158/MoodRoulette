using System.ComponentModel.DataAnnotations;
using MoodRoulette.Application.DTOs.Mood;

namespace MoodRoulette.Models.Admin;

public class ManageActivitiesViewModel
{
    public List<ActivityListItemViewModel> Activities { get; set; } = [];
    public List<MoodDto> AvailableMoods { get; set; } = [];
    
    public string? SearchQuery { get; set; }
    public string? SelectedCategory { get; set; }
    public Guid? SelectedMoodId { get; set; }
    
    public int TotalActivities { get; set; }
    public int PhysicalActivities { get; set; }
    public int CreativeActivities { get; set; }
    public int MindfulActivities { get; set; }
    public int SocialActivities { get; set; }
}

public class ActivityListItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public List<string> MoodNames { get; set; } = [];
    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }
}

public class CreateActivityViewModel
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title must be less than 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 120, ErrorMessage = "Duration must be between 1 and 120 minutes")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Please select at least one mood")]
    [MinLength(1, ErrorMessage = "Please select at least one mood")]
    public List<Guid> SelectedMoodIds { get; set; } = [];

    // Для отображения в форме
    public List<MoodDto> AvailableMoods { get; set; } = [];
}

public class EditActivityViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title must be less than 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 120, ErrorMessage = "Duration must be between 1 and 120 minutes")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Please select at least one mood")]
    [MinLength(1, ErrorMessage = "Please select at least one mood")]
    public List<Guid> SelectedMoodIds { get; set; } = [];

    public List<MoodDto> AvailableMoods { get; set; } = [];
    public int LikesCount { get; set; }
    public int DislikesCount { get; set; }
}
