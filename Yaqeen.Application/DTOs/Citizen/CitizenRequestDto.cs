namespace Yaqeen.Application.DTOs.Citizen
{
    /// <summary>
    /// Repesents the request payload required to vaildate citizen information.
    /// </summary>
    public class CitizenRequestDto
    {
        /// <summary>
        /// Citizen National Id.
        /// </summary>
        /// <example>1234567892</example>
        public String NationalId { get; set; } = string.Empty;


        /// <summary>
        /// Citizen date of birth.
        /// </summary>
        /// <example>2008-11-04</example>
        public DateTime DateOfBirth { get; set; } 

    }
}
