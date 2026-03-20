namespace MoodRoulette.Helpers;

public static class ViewHelpers
{
    public static string GetMoodEmoji(string moodName)
    {
        return moodName.ToLower() switch
        {
            "bored" => "😐",
            "sad" => "😢",
            "anxious" => "😰",
            "happy" => "😊",
            "energetic" => "⚡",
            "tired" => "😴",
            "lonely" => "🥺",
            "restless" => "🤯",
            _ => "🎭"
        };
    }

    public static string GetMoodClass(string moodName)
    {
        return "mood-" + moodName.ToLower();
    }

    public static string GetCategoryClass(string category)
    {
        return "badge-" + category.ToLower();
    }
}