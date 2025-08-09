using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public class UnknowErrorException(string message) : PaymentApiException(HttpStatusCode.InternalServerError, "Unknow Error", message)
    {
    }
}
