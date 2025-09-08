using Payments.Domain.Entities;
using Shared.Abstractions.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Payments.Domain.Repositories
{
    public interface IPaymentRepository : IRepository<Payment, Guid>
    {
        Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(Guid userId);
    }
}
