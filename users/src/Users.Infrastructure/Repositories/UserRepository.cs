using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Users.Domain.Entities;
using Users.Domain.Repositories;

namespace Users.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<User> _userManager;
        private readonly UserDbContext _context;

        public UserRepository(UserManager<User> userManager, UserDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task BlockUserAsync(User user, bool enableBlocking)
        {
            user.LockoutEnabled = enableBlocking;
            if (enableBlocking)
            {
                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            }
            else
            {
                user.LockoutEnd = null;
            }
            
            await _userManager.UpdateAsync(user);
        }

        public async Task CreateAsync(User user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors);
                throw new Exception($"Failed to create user: {errors}");
            }
            
            // Adicionar o usuário ao role "Usuario" por padrão
            await _userManager.AddToRoleAsync(user, "Usuario");
        }

        public async Task DeleteAsync(User user)
        {
            await _userManager.DeleteAsync(user);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Address)
                .Include(u => u.Contact)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetByNickNameAsync(string nickName)
        {
            return await _context.Users
                .Include(u => u.Address)
                .Include(u => u.Contact)
                .FirstOrDefaultAsync(u => u.NickName == nickName);
        }

        public async Task UpdateAsync(User user)
        {
            await _userManager.UpdateAsync(user);
        }
    }
}
