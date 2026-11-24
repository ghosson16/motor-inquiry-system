using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.DTOs.Inquiry;
using Motor.Inquiry.Application.ServiceContracts;

namespace Motor.Inquiry.API.Controllers
{
    public class MotorInquiryController(IInquiryService inquiryService) : BaseController
    {

        /// <summary>
        /// Retrieves citizen and vehicle inquiry details. 
        /// </summary>
        /// <param name="inquiryRequestDto"> The inquiry request details containing national Id,date of birth and vehicle plate information or sequence number.</param>
        /// <param name="cancellationToken"></param>
        /// <returns >Returns the vehicle inquiry result wrapped in ApiResponse.</returns>
        /// <response code="200">Returns the vehical details successfully.</response>
        /// <response code="400">If the request is invalid or fails.</response>
        /// <response code="404">If the requested citizen or vehicle not found.</response>
        /// <response code="500">If an unexpected internal error occurs.</response>
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(ApiResponse<InquiryResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        [EnableRateLimiting("tokenPolicy")]
        public async Task<IActionResult> Inquiry(InquiryRequestDto inquiryRequestDto, CancellationToken cancellationToken)
        {
            var response = await inquiryService.HandleInquiryAsync(inquiryRequestDto, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }
    }
}

