using Serilog.Core;
using Serilog.Events;
using System.Text.RegularExpressions;

namespace Motor.Inquiry.API.Middlewares.Logging
{
    public partial class SensitiveDataMaskingEnricher : ILogEventEnricher
    {
        private static readonly HashSet<string> SensitivePropertyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "secret", "token", "apikey", "api_key",
        "connectionstring", "connection_string", "authorization", "ssn", "socialsecurity"
    };

        private static readonly Regex MyNationalIdRegex = new Regex(@"\b[1]\d{7,9}\b", RegexOptions.Compiled);

        private static readonly Regex MySequenceNumberRegex = new Regex(@"\b\d{10}\b", RegexOptions.Compiled);

        private static readonly Regex MyPlateRegex = new Regex(@"\b\d{1,4}[_\s-]?[A-Za-z]{3}\b", RegexOptions.Compiled);

        private static readonly Regex MyPlateQueryRegex = new Regex(@"(PlateNumbers|PlateLetters)=([^&])*", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var propertiesToUpdate = new List<LogEventProperty>();

            foreach (var property in logEvent.Properties)
            {
                if (SensitivePropertyNames.Contains(property.Key))
                {
                    propertiesToUpdate.Add(
                        propertyFactory.CreateProperty(property.Key, "***REDACTED***"));
                }
                else if (property.Value is ScalarValue scalar &&
                     scalar.Value is string stringValue)
                {
                    var masked = MaskSensitivePatterns(stringValue);
                    if (masked != stringValue)
                    {
                        propertiesToUpdate.Add(
                            propertyFactory.CreateProperty(property.Key, masked));
                    }
                }
            }

            foreach (var prop in propertiesToUpdate)
            {
                logEvent.AddOrUpdateProperty(prop);
            }
        }

        private static string MaskSensitivePatterns(string value)
        {
            if (Guid.TryParse(value, out _))
            {
                return value;
            }

            value = MyNationalIdRegex.Replace(value, m => $"******{m.Value[^4..]}");

            value = MySequenceNumberRegex.Replace(value, m => $"******{m.Value[^4..]}");

            value = MyPlateRegex.Replace(value, m => $"****_{m.Value[^3..]}");

            value = MyPlateQueryRegex.Replace(value, "$1=***");

            return value;
        }

    }
}
