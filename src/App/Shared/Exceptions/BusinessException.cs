using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public class BusinessException(string message) : PaymentApiException(HttpStatusCode.BadRequest, "Bad Request", message)
    {
    }
}
