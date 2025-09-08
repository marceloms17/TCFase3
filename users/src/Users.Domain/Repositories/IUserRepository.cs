using System;
using System.Threading.Tasks;
using Users.Domain.Entities;

namespace Users.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(Guid id);
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByNickNameAsync(string nickName);
        Task CreateAsync(User user, string password);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
        Task BlockUserAsync(User user, bool enableBlocking);
    }
}
