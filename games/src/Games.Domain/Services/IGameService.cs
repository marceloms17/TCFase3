using Games.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Games.Domain.Services
{
    public interface IGameService
    {
        Task<IEnumerable<Game>> GetAllAsync();
        Task<Game> GetByIdAsync(Guid id);
        Task<Game> AddAsync(Game game);
        Task<Game> UpdateAsync(Game game);
        Task<bool> DeleteAsync(Guid id);
        
        // Adicione referência para DTOs no domain ou mova IGameService para Application
        Task<(bool IsSuccess, Game Game, string ErrorMessage)> CreateGameAsync(object request);
        Task<(bool IsSuccess, Game Game, string ErrorMessage)> UpdateGameAsync(object request);
    }
}
