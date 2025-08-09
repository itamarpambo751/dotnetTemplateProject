using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public class NotFoundException(string message) : PaymentApiException(HttpStatusCode.NotFound, "Not Found", message)
    {
    }
}
