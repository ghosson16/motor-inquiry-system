using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Yaqeen.Application.Common.Models;
using Yaqeen.Application.DTOs.Citizen;
using Yaqeen.Application.ServiceContracts;
namespace Yaqeen.API.Controllers
{
    public class CitizenController(ICitizenService citizenService) : BaseController
    {

        /// <summary>
        /// Retrieves citizen inquiry details. 
        /// </summary>
        /// <param name="CitizenRequest"> The request containing national Id and date of birth.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Returns the citizen details wrapped in ApiResponse.</returns>
        /// <response code="200">Returns the citizen details successfully.</response>
        /// <response code="400">If the request is invalid or fails.</response>
        /// <response code="500">If an unexpected internal error occurs.</response>
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(ApiResponse<CitizenResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        [EnableRateLimiting("tokenPolicy")]

        public async Task<IActionResult> Validate(CitizenRequestDto CitizenRequest, CancellationToken cancellationToken)
        {
            var response = await citizenService.ValidateCitizenAsync(CitizenRequest, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }


        /// <summary>
        /// Retrieves citizen addresses.
        /// </summary>
        /// <param name="addressRequest">The request containing national Id.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Returns the citizen addresses wrapped in ApiResponse.</returns>
        /// <response code="200">Returns the citizen addresses successfully.</response>
        /// <response code="400">If the request is invalid or fails.</response>
        /// <response code="500">If an unexpected internal error occurs.</response>
        [HttpGet("{NationalId}/[action]")]
        [ProducesResponseType(typeof(ApiResponse<List<AddressResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        [EnableRateLimiting("tokenPolicy")]
        public async Task<IActionResult> Addresses([FromRoute] AddressRequestDto addressRequest, CancellationToken cancellationToken)
        {
            var response = await citizenService.GetCitizenAddressesAsync(addressRequest, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }
    }
}