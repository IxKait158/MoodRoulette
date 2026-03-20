namespace MoodRoulette.Domain.Entities;

public class Mood
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ICollection<MoodActivity> MoodActivities { get; set; } = [];
}