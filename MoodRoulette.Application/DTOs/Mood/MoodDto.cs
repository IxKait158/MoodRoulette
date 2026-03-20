namespace MoodRoulette.Application.DTOs.Mood;

public class MoodDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}