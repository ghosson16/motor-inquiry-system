namespace Yaqeen.Application.DTOs.Vehicle
{
    /// <summary>
    /// Repesents the request path parameter for retrieving vehicle details by Sequence Number.
    /// </summary>
    public class SequenceNumberRequestDto
    {
        /// <summary>
        /// Vehicle Sequence Number.
        /// </summary>
        /// <example>1029384756</example>
        public string SequenceNumber { get; set; } = string.Empty;

    }
}
