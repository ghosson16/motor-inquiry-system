namespace Yaqeen.Application.DTOs.Vehicle
{
    /// <summary>
    /// Repesents the request query parameters for retrieving vehicle details by plate number and letters.
    /// </summary>
    public class PlateRequestDto
    {
        /// <summary>
        /// Vehicle plate digits.
        /// </summary>
        /// <example>482</example>
        public string PlateNumbers { get; set; } = string.Empty;

        /// <summary>
        /// Vehicle plate digits.
        /// </summary>
        /// <example>WXY</example>
        public string PlateLetters { get; set; } = string.Empty;
    }
}
