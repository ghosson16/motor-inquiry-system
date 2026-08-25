namespace Motor.Inquiry.Application.Options
{
    public class InquiryOptions
    {
        public const string SectionName = "InquiryOptions";

        public int LogRetentionDays { get; set; } = 30;

    }
}
