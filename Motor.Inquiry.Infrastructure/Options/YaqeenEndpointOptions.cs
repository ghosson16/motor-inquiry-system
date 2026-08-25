namespace Motor.Inquiry.Infrastructure.Options
{
    public class YaqeenEndpointOptions
    {
        public const string SectionName = "YaqeenApi";

        public string ValidateCitizenEndpoint { get; set; } = string.Empty;
        public string AddressByNationalIdEndpoint { get; set; } = string.Empty;
        public string VehicleBySequenceNumberEndpoint { get; set; } = string.Empty;
        public string VehicleByPlateEndpoint { get; set; } = string.Empty;
    }
}
