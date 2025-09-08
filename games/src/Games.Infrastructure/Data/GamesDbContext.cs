using Microsoft.EntityFrameworkCore;
using Games.Domain.Entities;

namespace Games.Infrastructure.Data
{
    public class GamesDbContext : DbContext
    {
        public GamesDbContext(DbContextOptions<GamesDbContext> options) : base(options) { }
        public DbSet<Game> Games => Set<Game>();
        public DbSet<GameGenre> GameGenres => Set<GameGenre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // TODO: apply configurations copied from monolith (GameConfiguration, etc.)
        }
    }
}
