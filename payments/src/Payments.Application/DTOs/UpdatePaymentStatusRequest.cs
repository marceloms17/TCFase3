using Payments.Domain.Entities;
using System;

namespace Payments.Application.DTOs
{
    public class UpdatePaymentStatusRequest
    {
        public Guid Id { get; set; }
        public PaymentStatus Status { get; set; }
    }
}
