namespace Motor.Inquiry.Application.Options
{
    public class CacheOptions
    {
        public const string SectionName = "CacheSettings";

        public int SlidingExpirationInSeconds { get; set; } = 30;
        public int AbsoluteExpirationInMinutes { get; set; } = 5;
    }
}
