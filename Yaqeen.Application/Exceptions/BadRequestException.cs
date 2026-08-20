using System.Net;

namespace Yaqeen.Application.Exceptions
{
    public sealed class BadRequestException(string message) : AppException(message, HttpStatusCode.BadRequest)
    {
    }
}
