using System;
using System.Collections.Generic;
using System.Text;

namespace Motor.Inquiry.Application.DTOs
{
    /// <summary>
    /// Repesents the request data required to perform a motor inquiry.
    /// </summary>
    public class InquiryRequestDto
    {
        /// <summary>
        /// The national Id of the vehicle owner and must be exactly 10 digites.
        /// </summary>
        /// <example>1234567892</example>
        public string NationalId { get; set; } = string.Empty;

        /// <summary>
        /// The date of birth of the owner in yyyy-mm-dd format and cannot be in the future.
        /// </summary>
        /// <example>2008-11-04</example>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// The sequence number of the vehicle. Required if plate numbers and plate letters are not provided.
        /// </summary>
        /// <example>1029384756</example>
        public string? SequenceNumber { get; set; }

        /// <summary>
        /// The plate numbers of the vehicle. Required if sequence number is not provided.
        /// </summary>
        /// <example></example>
        public string? PlateNumbers { get; set; }

        /// <summary>
        /// The plate letters of the vehicle. Required if sequence number is not provided and must be exactly 3 characters.
        /// </summary>
        /// <example></example>
        public string? PlateLetters { get; set; }
    }
}
