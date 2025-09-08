using Payments.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Payments.Domain.Services
{
    public interface IPaymentService
    {
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment> GetPaymentByIdAsync(Guid id);
        Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(Guid userId);
        Task<Payment> ProcessPaymentAsync(Payment payment);
        Task<Payment> UpdatePaymentStatusAsync(Guid id, PaymentStatus status);
        Task<bool> DeletePaymentAsync(Guid id);
    }
}
