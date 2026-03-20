using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MoodRoulette.Domain.Entities;
using MoodRoulette.Domain.Enums;

namespace MoodRoulette.Infrastructure.Data.Seed;

public class DataSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public DataSeeder(AppDbContext context, IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync()
    {
        if (await _context.Users.AnyAsync())
        {
            return;
        }

        await SeedUsersAsync();
        await SeedMoodsAsync();
        await SeedActivitiesAsync();

        await _context.SaveChangesAsync();

        await SeedMoodActivitiesAsync();

        await _context.SaveChangesAsync();
    }

    private async Task SeedUsersAsync()
    {
        var admin = new User
        {
            Username = "ADMIN",
            Email = "admin@moodroulette.com",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = _passwordHasher.HashPassword(admin, "Admin123!");

        var testUser = new User
        {
            Username = "USER",
            Email = "user@test.com",
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };
        testUser.PasswordHash = _passwordHasher.HashPassword(testUser, "User123!");

        await _context.Users.AddRangeAsync(admin, testUser);
    }

    private async Task SeedMoodsAsync()
    {
        var moods = new List<Mood>
        {
            new() { Name = "Bored", Description = "You have nothing interesting to do and need some inspiration" },
            new() { Name = "Sad", Description = "Feeling down or blue and need a mood boost" },
            new() { Name = "Anxious", Description = "Feeling worried, stressed, or overwhelmed" },
            new() { Name = "Happy", Description = "In a good mood and want to maintain or amplify it" },
            new() { Name = "Energetic", Description = "Full of energy and ready for action" },
            new() { Name = "Tired", Description = "Low on energy and need gentle activities or rest" },
            new() { Name = "Lonely", Description = "Feeling disconnected and wanting social connection" },
            new() { Name = "Restless", Description = "Can't sit still and need to move or create something" }
        };

        await _context.Moods.AddRangeAsync(moods);
    }

    private async Task SeedActivitiesAsync()
    {
        var activities = new List<Activity>
        {
            // ========== PHYSICAL ACTIVITIES (12) ==========
            new()
            {
                Title = "5-Minute Stretching Routine",
                Description = "Simple full-body stretches to release tension and improve flexibility",
                Category = ActivityCategory.Physical,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Walk Around the Block",
                Description = "Take a quick outdoor walk to get fresh air and clear your mind",
                Category = ActivityCategory.Physical,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Dance to Your Favorite Song",
                Description = "Put on music you love and move",
                Category = ActivityCategory.Physical,
                DurationMinutes = 3
            },
            new()
            {
                Title = "10 Push-ups or Squats",
                Description = "Quick strength exercise to get your blood flowing",
                Category = ActivityCategory.Physical,
                DurationMinutes = 2
            },
            new()
            {
                Title = "Jump Rope for 2 Minutes",
                Description = "High-energy cardio burst (or pretend if you don't have a rope!)",
                Category = ActivityCategory.Physical,
                DurationMinutes = 2
            },
            new()
            {
                Title = "Yoga Sun Salutations",
                Description = "Flow through 3-5 sun salutations to energize body and mind",
                Category = ActivityCategory.Physical,
                DurationMinutes = 7
            },
            new()
            {
                Title = "Climb Stairs for 3 Minutes",
                Description = "Quick cardio boost using stairs in your building or home",
                Category = ActivityCategory.Physical,
                DurationMinutes = 3
            },
            new()
            {
                Title = "Shadow Boxing",
                Description = "Throw some punches in the air to release energy and stress",
                Category = ActivityCategory.Physical,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Plank Challenge",
                Description = "Hold a plank for as long as you can, rest, and repeat",
                Category = ActivityCategory.Physical,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Hula Hoop",
                Description = "Spin a hula hoop (real or imaginary) around your waist",
                Category = ActivityCategory.Physical,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Balance Exercise",
                Description = "Stand on one leg, close your eyes, and test your balance",
                Category = ActivityCategory.Physical,
                DurationMinutes = 3
            },
            new()
            {
                Title = "Desk Yoga",
                Description = "Gentle stretches you can do while sitting at your desk",
                Category = ActivityCategory.Physical,
                DurationMinutes = 5
            },

            // ========== CREATIVE ACTIVITIES (10) ==========
            new()
            {
                Title = "Doodle for 5 Minutes",
                Description = "Draw random shapes, patterns, or anything that comes to mind",
                Category = ActivityCategory.Creative,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Write 3 Things You're Grateful For",
                Description = "Quick gratitude journaling to shift perspective",
                Category = ActivityCategory.Creative,
                DurationMinutes = 3
            },
            new()
            {
                Title = "Take 5 Creative Photos",
                Description = "Find interesting angles, patterns, or light in your surroundings",
                Category = ActivityCategory.Creative,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Write a Haiku",
                Description = "Compose a 5-7-5 syllable poem about your current mood",
                Category = ActivityCategory.Creative,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Create a Playlist",
                Description = "Curate 5-10 songs that match your current vibe",
                Category = ActivityCategory.Creative,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Color Something",
                Description = "Use crayons, markers, or a coloring app to fill in patterns",
                Category = ActivityCategory.Creative,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Rearrange Your Desk/Room",
                Description = "Move things around to create a fresh perspective",
                Category = ActivityCategory.Creative,
                DurationMinutes = 15
            },
            new()
            {
                Title = "Freestyle Rap or Sing",
                Description = "Make up lyrics about your day and perform them out loud",
                Category = ActivityCategory.Creative,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Build Something with Random Objects",
                Description = "Create a sculpture or structure from items around you",
                Category = ActivityCategory.Creative,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Design Your Dream Room",
                Description = "Sketch or describe your ideal living space",
                Category = ActivityCategory.Creative,
                DurationMinutes = 10
            },

            // ========== MINDFUL ACTIVITIES (10) ==========
            new()
            {
                Title = "Box Breathing (4-4-4-4)",
                Description = "Inhale for 4 seconds, hold for 4, exhale for 4, hold for 4. Repeat 5 times.",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 3
            },
            new()
            {
                Title = "Body Scan Meditation",
                Description = "Close your eyes and mentally scan from head to toe, noticing sensations",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 7
            },
            new()
            {
                Title = "Watch Clouds or Stars",
                Description = "Look at the sky and observe without judgment",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Mindful Tea/Coffee Ritual",
                Description = "Slowly prepare and savor a warm beverage with full attention",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 10
            },
            new()
            {
                Title = "5-4-3-2-1 Grounding Exercise",
                Description = "Name 5 things you see, 4 you hear, 3 you feel, 2 you smell, 1 you taste",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Listen to Nature Sounds",
                Description = "Close your eyes and listen to rain, ocean waves, or forest ambience",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Loving-Kindness Meditation",
                Description = "Send positive wishes to yourself, loved ones, and all beings",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 7
            },
            new()
            {
                Title = "Observe One Object Closely",
                Description = "Pick something nearby and study every detail for 5 minutes",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Progressive Muscle Relaxation",
                Description = "Tense and release each muscle group from toes to head",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Mindful Eating",
                Description = "Eat one small snack slowly, noticing texture, taste, and smell",
                Category = ActivityCategory.Mindful,
                DurationMinutes = 5
            },

            // ========== SOCIAL ACTIVITIES (10) ==========
            new()
            {
                Title = "Send a Meme to a Friend",
                Description = "Share something funny to brighten someone's day",
                Category = ActivityCategory.Social,
                DurationMinutes = 2
            },
            new()
            {
                Title = "Call Someone You Haven't Talked to in a While",
                Description = "Reconnect with an old friend or family member",
                Category = ActivityCategory.Social,
                DurationMinutes = 15
            },
            new()
            {
                Title = "Compliment a Stranger",
                Description = "Say something nice to someone you don't know",
                Category = ActivityCategory.Social,
                DurationMinutes = 1
            },
            new()
            {
                Title = "Write a Thank You Message",
                Description = "Text or email someone to express appreciation",
                Category = ActivityCategory.Social,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Join an Online Community Discussion",
                Description = "Comment on a Reddit, Discord, or forum post about your interests",
                Category = ActivityCategory.Social,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Share Your Current Mood on Social Media",
                Description = "Post an honest update about how you're feeling",
                Category = ActivityCategory.Social,
                DurationMinutes = 3
            },
            new()
            {
                Title = "Video Call a Pet Owner and Ask to See Their Pet",
                Description = "Get some virtual pet therapy from a friend's animal",
                Category = ActivityCategory.Social,
                DurationMinutes = 10
            },
            new()
            {
                Title = "Plan a Future Hangout",
                Description = "Message a friend and schedule something fun for next week",
                Category = ActivityCategory.Social,
                DurationMinutes = 5
            },
            new()
            {
                Title = "Leave a Positive Comment on Someone's Post",
                Description = "Spread kindness on social media by encouraging someone",
                Category = ActivityCategory.Social,
                DurationMinutes = 2
            },
            new()
            {
                Title = "Ask Someone About Their Day",
                Description = "Show genuine interest in how someone is doing",
                Category = ActivityCategory.Social,
                DurationMinutes = 10
            }
        };

        await _context.Activities.AddRangeAsync(activities);
    }

    private async Task SeedMoodActivitiesAsync()
    {
        var moods = await _context.Moods.ToListAsync();
        var activities = await _context.Activities.ToListAsync();

        if (!moods.Any() || !activities.Any())
        {
            throw new InvalidOperationException("Moods or Activities not found in database. Make sure to call SaveChanges before SeedMoodActivitiesAsync.");
        }

        var bored = moods.FirstOrDefault(m => m.Name == "Bored");
        var sad = moods.FirstOrDefault(m => m.Name == "Sad");
        var anxious = moods.FirstOrDefault(m => m.Name == "Anxious");
        var happy = moods.FirstOrDefault(m => m.Name == "Happy");
        var energetic = moods.FirstOrDefault(m => m.Name == "Energetic");
        var tired = moods.FirstOrDefault(m => m.Name == "Tired");
        var lonely = moods.FirstOrDefault(m => m.Name == "Lonely");
        var restless = moods.FirstOrDefault(m => m.Name == "Restless");

        if (bored == null || sad == null || anxious == null || happy == null ||
            energetic == null || tired == null || lonely == null || restless == null)
        {
            var missingMoods = new List<string>();
            if (bored == null) missingMoods.Add("Bored");
            if (sad == null) missingMoods.Add("Sad");
            if (anxious == null) missingMoods.Add("Anxious");
            if (happy == null) missingMoods.Add("Happy");
            if (energetic == null) missingMoods.Add("Energetic");
            if (tired == null) missingMoods.Add("Tired");
            if (lonely == null) missingMoods.Add("Lonely");
            if (restless == null) missingMoods.Add("Restless");

            throw new InvalidOperationException($"Missing moods in database: {string.Join(", ", missingMoods)}");
        }

        var moodActivities = new List<MoodActivity>();

        // ========== BORED → Creative + Social + некоторые Physical ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Creative ||
            a.Category == ActivityCategory.Social ||
            a.Title.Contains("Dance") ||
            a.Title.Contains("Photos")))
        {
            moodActivities.Add(new MoodActivity { MoodId = bored.Id, ActivityId = activity.Id });
        }

        // ========== SAD → Creative + Social + Mindful ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Creative ||
            a.Category == ActivityCategory.Social ||
            a.Category == ActivityCategory.Mindful))
        {
            moodActivities.Add(new MoodActivity { MoodId = sad.Id, ActivityId = activity.Id });
        }

        // ========== ANXIOUS → Mindful + лёгкие Physical ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Mindful ||
            a.Title.Contains("Stretch") ||
            a.Title.Contains("Walk") ||
            a.Title.Contains("Yoga") ||
            a.Title.Contains("Breathing")))
        {
            moodActivities.Add(new MoodActivity { MoodId = anxious.Id, ActivityId = activity.Id });
        }

        // ========== HAPPY → всё кроме грустных Mindful ==========
        foreach (var activity in activities.Where(a =>
            a.Category != ActivityCategory.Mindful ||
            a.Title.Contains("Dance") ||
            a.Title.Contains("Creative")))
        {
            moodActivities.Add(new MoodActivity { MoodId = happy.Id, ActivityId = activity.Id });
        }

        // ========== ENERGETIC → Physical + Creative + Social ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Physical ||
            a.Category == ActivityCategory.Social ||
            (a.Category == ActivityCategory.Creative && a.DurationMinutes <= 10)))
        {
            moodActivities.Add(new MoodActivity { MoodId = energetic.Id, ActivityId = activity.Id });
        }

        // ========== TIRED → Mindful + лёгкие Creative ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Mindful ||
            (a.Category == ActivityCategory.Creative && a.DurationMinutes <= 7) ||
            a.Title.Contains("Desk Yoga") ||
            a.Title.Contains("Stretching")))
        {
            moodActivities.Add(new MoodActivity { MoodId = tired.Id, ActivityId = activity.Id });
        }

        // ========== LONELY → Social + некоторые Creative ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Social ||
            a.Title.Contains("Write") ||
            a.Title.Contains("Playlist")))
        {
            moodActivities.Add(new MoodActivity { MoodId = lonely.Id, ActivityId = activity.Id });
        }

        // ========== RESTLESS → Physical + Creative ==========
        foreach (var activity in activities.Where(a =>
            a.Category == ActivityCategory.Physical ||
            a.Category == ActivityCategory.Creative))
        {
            moodActivities.Add(new MoodActivity { MoodId = restless.Id, ActivityId = activity.Id });
        }

        await _context.MoodActivities.AddRangeAsync(moodActivities);
    }
}