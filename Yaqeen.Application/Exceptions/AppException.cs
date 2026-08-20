using System.Net;

namespace Yaqeen.Application.Exceptions
{
    public abstract class AppException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError) : Exception(message)
    {
        public HttpStatusCode StatusCode { get; } = statusCode;
    }
}
