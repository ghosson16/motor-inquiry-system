using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Yaqeen.Application.Common.Models;
using Yaqeen.Application.DTOs.Vehicle;
using Yaqeen.Application.ServiceContracts;

namespace Yaqeen.API.Controllers
{
    public class VehicleController(IVehicleService vehicleService) : BaseController
    {

        /// <summary>
        /// Retrieves vehicle inquiry details. 
        /// </summary>
        /// <param name="sequenceNumberRequest"> The request path containing sequence number.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Returns the vehicle inquiry result wrapped in ApiResponse.</returns>
        /// <response code="200">Returns the vehicle details successfully.</response>
        /// <response code="400">If the request payload contains invalids parameters.</response>
        /// <response code="404">If the requested vehicle not found.</response>
        /// <response code="500">If an unexpected internal error occurs.</response>
        [HttpGet("{SequenceNumber}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [Produces("application/json")]

        [EnableRateLimiting("tokenPolicy")]
        public async Task<IActionResult> Vehicle([FromRoute] SequenceNumberRequestDto sequenceNumberRequest, CancellationToken cancellationToken)
        {
            var response = await vehicleService.GetVehicleBySequenceNumberAsync(sequenceNumberRequest, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }

        /// <summary>
        /// Retrieves vehicle inquiry details. 
        /// </summary>
        /// <param name="vehiclePlateRequest"> The request query containing plate numbers and plate letters.</param>
        /// <param name="cancellationToken"></param>
        /// <returns>Returns the vehicle inquiry result wrapped in ApiResponse.</returns>
        /// <response code="200">Returns the vehicle details successfully.</response>
        /// <response code="400">If the request payload contains invailds parameters.</response>
        /// <response code="404">If the requested vehicle not found.</response>
        /// <response code="500">If an unexpected internal error occurs.</response>
        [HttpGet("[action]")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]

        [EnableRateLimiting("tokenPolicy")]
        public async Task<IActionResult> Plate([FromQuery] PlateRequestDto vehiclePlateRequest, CancellationToken cancellationToken)
        {
            var response = await vehicleService.GetVehicleByPlateAsync(vehiclePlateRequest, cancellationToken);
            return OKResponse(response, "OperationSuccess");
        }
    }
}
