namespace MoodRoulette.Application.Common.Exceptions;

public class InvalidMoodException : Exception
{
    public InvalidMoodException(string message) : base(message) { }
}