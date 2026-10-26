namespace Motor.Inquiry.API.Options
{
    public class CorsOption
    {
        public const string SectionName = "CorsSettings";
        public string[] AllowedOrigins { get; set; } = [];
    }
}
