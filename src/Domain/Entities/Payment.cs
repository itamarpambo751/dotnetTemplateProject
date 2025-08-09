namespace Payment.Domain.Entities
{
    public class PaymentEntity
    {
        public Guid Id { get; set; }                
        public string ExternalPaymentId { get; set; } = string.Empty; 
        public string Reference { get; set; } = string.Empty;         
        public decimal Amount { get; set; }                          
        public string Currency { get; set; } = "AOA";                 
        public PaymentMethod Method { get; set; }                     
        public PaymentStatus Status { get; set; }                     

        public string ExternalClientId { get; set; } = string.Empty;
        public string ExternalServiceId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? ExpiredAt { get; set; }

        public string Notes { get; set; } = string.Empty;
        public decimal RefundedAmount { get; set; }
        public ICollection<RefundEntity> Refunds { get; set; } = [];
    }

    public enum PaymentMethod
    {
        MulticaixaExpress,
        UnitelMoney,
        ReferencePayment,
        BankTransfer
    }

    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Expired,
        Cancelled,
        Refunded,
        Unknown
    }
}
