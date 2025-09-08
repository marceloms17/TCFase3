using System;
using System.Threading.Tasks;

namespace Users.Domain.Services
{
    public interface IUserService
    {
        Task<object> GetByIdAsync(Guid id);
        Task<object> GetByEmailAsync(string email);
        Task<object> GetByNickNameAsync(string nickName);
        Task CreateAsync(object request);
        Task UpdateAsync(object request);
        Task DeleteAsync(Guid id);
        Task BlockUserAsync(Guid id, bool enableBlocking);
    }
}
