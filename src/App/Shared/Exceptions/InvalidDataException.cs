using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public class InvalidDataProvidedException(string message) : PaymentApiException(HttpStatusCode.BadRequest, "Invalid Data", message)
    {
    }
}
