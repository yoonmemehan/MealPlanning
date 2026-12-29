namespace MealPlan.Domain;

// Legacy menu dates and cutoff columns contain business-local wall-clock values.
// Keep those values intact; all hosts use the same configured timezone.
public static class BusinessClock
{
    private static TimeZoneInfo _zone = TimeZoneInfo.Local;
    public static void Configure(string? timeZoneId) => _zone = string.IsNullOrWhiteSpace(timeZoneId)
        ? TimeZoneInfo.Local : TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _zone);
    public static DateTime Today => Now.Date;
}
