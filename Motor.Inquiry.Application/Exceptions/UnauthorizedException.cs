using System.Net;

namespace Motor.Inquiry.Application.Exceptions
{
    public sealed class UnauthorizedException(string message) : AppException(message, HttpStatusCode.Unauthorized)
    {

    }
}
