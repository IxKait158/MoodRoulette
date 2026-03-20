namespace MoodRoulette.Domain.Entities;

public class MoodActivity
{
    public Guid MoodId { get; set; }
    public Mood Mood { get; set; } = null!;

    public Guid ActivityId { get; set; }
    public Activity Activity { get; set; } = null!;
}