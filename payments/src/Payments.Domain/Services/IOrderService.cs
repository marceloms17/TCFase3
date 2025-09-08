using Payments.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Payments.Domain.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order> GetOrderByIdAsync(Guid id);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid userId);
        Task<Order> CreateOrderAsync(Order order);
        Task<Order> UpdateOrderStatusAsync(Guid id, OrderStatus status);
        Task<bool> DeleteOrderAsync(Guid id);
    }
}
