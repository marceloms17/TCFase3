using Games.Domain.Entities;
using Shared.Abstractions.Repositories;
using System;

namespace Games.Domain.Repositories
{
    public interface IGameRepository : IRepository<Game, Guid>
    {
        // Métodos específicos do repositório de jogos, se necessário
    }
}
