namespace Payment.Domain.Contants
{
    public static class ExceptionsMessages
    {
        public const string PaymentNotFound = "Payment not found.";
        public const string PaymentAlreadyExists = "Payment with the same reference already exists.";
        public const string InvalidPaymentStatus = "Invalid payment status.";
        public const string PaymentMethodNotSupported = "Payment method not supported.";
        public const string PaymentAmountMustBePositive = "Payment amount must be greater than zero.";
    }
}