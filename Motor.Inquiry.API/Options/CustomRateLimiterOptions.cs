namespace Motor.Inquiry.API.Options
{
    public class CustomRateLimiterOptions
    {
        public const string SectionName = "RateLimiting";

        public int TokenLimit {  get; set; } = 10;
        public int TokensPerPeriod { get; set; } = 2;
        public int ReplenishmentPeriodInSecond { get; set; } = 10;
        public int QueueLimit { get; set; } = 0;
        
    }
}
