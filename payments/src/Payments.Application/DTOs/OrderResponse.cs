using Payments.Domain.Entities;
using Shared.Contracts.Responses;
using System;
using System.Collections.Generic;

namespace Payments.Application.DTOs
{
    public class OrderResponse : BaseResponse
    {
        public Guid UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
        public Guid? PaymentId { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public string GameTitle { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
