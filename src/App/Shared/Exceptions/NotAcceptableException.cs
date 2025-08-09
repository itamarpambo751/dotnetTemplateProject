using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public class NotAcceptableException(string message) : PaymentApiException(HttpStatusCode.NotAcceptable, "Not acceptable", message)
    {
    }
}
