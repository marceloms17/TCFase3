using Games.Domain.Entities;
using Games.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Games.Infrastructure.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly GameDbContext _context;

        public GameRepository(GameDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Game>> GetAllAsync()
        {
            return await _context.Games
                .Include(g => g.Genres)
                .ThenInclude(gg => gg.GenreType)
                .ToListAsync();
        }

        public async Task<Game> GetByIdAsync(Guid id)
        {
            return await _context.Games
                .Include(g => g.Genres)
                .ThenInclude(gg => gg.GenreType)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Game> AddAsync(Game entity)
        {
            await _context.Games.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Game> UpdateAsync(Game entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Games.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
