using Shared.Abstractions.Domain;
using System;
using System.Collections.Generic;

namespace Payments.Domain.Entities
{
    public class Order : Entity
    {
        public Guid UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "BRL";
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public Guid? PaymentId { get; set; }
        public Payment Payment { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public enum OrderStatus
    {
        Created,
        PaymentPending,
        Paid,
        Processing,
        Shipped,
        Delivered,
        Cancelled,
        Refunded
    }
}
