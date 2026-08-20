using System.Net;

namespace Motor.Inquiry.Application.Exceptions
{
    public sealed class NotFoundException(string message) : AppException(message, HttpStatusCode.NotFound)
    {
    }
}
