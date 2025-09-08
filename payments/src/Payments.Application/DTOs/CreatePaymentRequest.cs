using System;

namespace Payments.Application.DTOs
{
    public class CreatePaymentRequest
    {
        public Guid UserId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "BRL";
        public string PaymentMethod { get; set; }
        public string Description { get; set; }
    }
}
