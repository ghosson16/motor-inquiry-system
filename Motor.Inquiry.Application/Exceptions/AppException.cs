using System.Net;

namespace Motor.Inquiry.Application.Exceptions
{
    public abstract class AppException(string message,
        HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : Exception(message)
    {
        public HttpStatusCode StatusCode { get; } = statusCode;
    }
}
