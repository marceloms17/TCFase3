using System;
using System.Collections.Generic;

namespace Payments.Application.DTOs
{
    public class CreateOrderRequest
    {
        public Guid UserId { get; set; }
        public string Currency { get; set; } = "BRL";
        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }

    public class CreateOrderItemDto
    {
        public Guid GameId { get; set; }
        public string GameTitle { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
