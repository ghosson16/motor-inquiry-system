using System.Net;

namespace Motor.Inquiry.Application.Exceptions
{
    public sealed class ExternalServiceException(string message) : AppException(message, HttpStatusCode.BadGateway)
    {
    }
}
