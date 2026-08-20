using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Motor.Inquiry.Application.Common.Models;
using Motor.Inquiry.Application.Resources;

namespace Motor.Inquiry.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BaseController : ControllerBase
    {
        protected IStringLocalizer<SharedResources> Localizer => HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResources>>();

        public IActionResult OKResponse<T> (T data, string? messageKey = null)
        {
            var localizerMessage = messageKey != null ? Localizer[messageKey].Value : null;
            return Ok(ApiResponse<T>.SuccessResponse(data, localizerMessage));
        }
    }
}
