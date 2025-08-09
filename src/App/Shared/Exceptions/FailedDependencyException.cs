using System.Net;

namespace Payment.Application.Shared.Exceptions 
{
    public class FailedDependencyException(string message) : PaymentApiException(HttpStatusCode.FailedDependency, "Failed Dependency", message)
    {
    }
}
