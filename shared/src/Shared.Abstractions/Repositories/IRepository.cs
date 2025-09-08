using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shared.Abstractions.Domain;

namespace Shared.Abstractions.Repositories
{
    public interface IRepository<TEntity, TId> 
        where TEntity : Entity
        where TId : struct
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> GetByIdAsync(TId id);
        Task<TEntity> AddAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task<bool> DeleteAsync(TId id);
    }
}
