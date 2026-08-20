using System.Net;

namespace Yaqeen.Application.Exceptions
{
    public sealed class NotFoundException(string message) : AppException(message, HttpStatusCode.NotFound)
    {
    }
}
