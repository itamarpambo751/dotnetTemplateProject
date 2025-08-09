using System.Net;

namespace Payment.Application.Shared.Exceptions
{
    public interface IPaymentApiException
    {
        HttpStatusCode StatusCode { get; }
        string Title { get; }
        string Message { get; }
    }
    public class PaymentApiException(HttpStatusCode statusCode, string title, string message) : Exception(message)
    {
        public HttpStatusCode StatusCode { get; } = statusCode;
        public string Title { get; } = title;
    }
}
