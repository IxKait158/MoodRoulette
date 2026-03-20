using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Domain.Entities;

public class UserActivityFeedback
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public FeedbackReaction Reaction { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid ActivityId { get; set; }
    public Activity Activity { get; set; } = null!;
}