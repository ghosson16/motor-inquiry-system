namespace Motor.Inquiry.API.Options
{
    public class DatabaseOptions
    {
        public const string SectionName = "DatabaseSettings";

        public int MaxRetryCount { get; set; } = 10;
        public int MaxRetryDelayInSeconds {  get; set; } = 30;
    }
}
