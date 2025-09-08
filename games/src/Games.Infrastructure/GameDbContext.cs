using Games.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<GameGenre> GameGenres { get; set; }
        public DbSet<GenreType> GenreTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Game Configuration
            modelBuilder.Entity<Game>(entity =>
            {
                entity.ToTable("GMS_Games");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Rating).HasColumnType("decimal(3,1)");
                entity.Property(e => e.Developer).HasMaxLength(100);
                entity.Property(e => e.IndicatedAgeRating).HasMaxLength(10);
                entity.Property(e => e.HourPlayed).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ImageUrl).HasMaxLength(255);
            });

            // GenreType Configuration
            modelBuilder.Entity<GenreType>(entity =>
            {
                entity.ToTable("GMS_GenreTypes");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(50);
            });

            // GameGenre Configuration
            modelBuilder.Entity<GameGenre>(entity =>
            {
                entity.ToTable("GMS_GameGenres");
                entity.HasKey(e => new { e.IdGame, e.IdGenre });

                entity.HasOne(d => d.Game)
                    .WithMany(p => p.Genres)
                    .HasForeignKey(d => d.IdGame);

                entity.HasOne(d => d.GenreType)
                    .WithMany(p => p.GameGenres)
                    .HasForeignKey(d => d.IdGenre);
            });

            // Seed data for GenreTypes
            modelBuilder.Entity<GenreType>().HasData(
                new GenreType { Id = 1, Description = "Action" },
                new GenreType { Id = 2, Description = "Adventure" },
                new GenreType { Id = 3, Description = "RPG" },
                new GenreType { Id = 4, Description = "Strategy" },
                new GenreType { Id = 5, Description = "Simulation" },
                new GenreType { Id = 6, Description = "Sports" },
                new GenreType { Id = 7, Description = "Puzzle" },
                new GenreType { Id = 8, Description = "Racing" }
            );
        }
    }
}
