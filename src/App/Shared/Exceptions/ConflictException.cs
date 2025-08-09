using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public class ConflictException(string message) : PaymentApiException(HttpStatusCode.Conflict, "Conflict", message)
    {
    }
}
