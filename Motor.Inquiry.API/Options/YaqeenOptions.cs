namespace Motor.Inquiry.API.Options
{
    public class YaqeenOptions
    {
        public const string SectionName = "YaqeenApi";

        public string BaseUrl { get; set; } = string.Empty;
        public int RetryCount { get; set; } = 3;
        public int MedianFirstRetryDelayInSeconds { get; set; } = 1;
        public string ApiKey { get; set; } = string.Empty;
    }
}
