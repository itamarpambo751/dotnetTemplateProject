using System;

namespace Payment.Domain.Entities
{
    public class RefundEntity
    {
        public Guid Id { get; set; }
        public Guid PaymentId { get; set; }
        public decimal Amount { get; set; }
        public required string Reason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public required PaymentEntity Payment { get; set; }
    }
}
