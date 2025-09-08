using Games.Application.Services;
using Games.Domain.Entities;
using Games.Domain.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Games.Tests.Services
{
    public class GameServiceTests
    {
        private readonly Mock<IGameRepository> _mockRepository;
        private readonly GameService _service;

        public GameServiceTests()
        {
            _mockRepository = new Mock<IGameRepository>();
            _service = new GameService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllGames()
        {
            // Arrange
            var expectedGames = new List<Game>
            {
                new Game { Id = Guid.NewGuid(), Title = "Game 1", Price = 59.99m },
                new Game { Id = Guid.NewGuid(), Title = "Game 2", Price = 49.99m }
            };

            _mockRepository.Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(expectedGames);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(expectedGames.Count, result.Count());
            Assert.Equal(expectedGames, result);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnGame_WhenGameExists()
        {
            // Arrange
            var gameId = Guid.NewGuid();
            var expectedGame = new Game { Id = gameId, Title = "Test Game", Price = 59.99m };

            _mockRepository.Setup(repo => repo.GetByIdAsync(gameId))
                .ReturnsAsync(expectedGame);

            // Act
            var result = await _service.GetByIdAsync(gameId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedGame.Id, result.Id);
            Assert.Equal(expectedGame.Title, result.Title);
            Assert.Equal(expectedGame.Price, result.Price);
        }

        [Fact]
        public async Task AddAsync_ShouldAddGameAndReturnIt()
        {
            // Arrange
            var game = new Game { Title = "New Game", Price = 69.99m };
            var addedGame = new Game { Id = Guid.NewGuid(), Title = "New Game", Price = 69.99m };

            _mockRepository.Setup(repo => repo.AddAsync(game))
                .ReturnsAsync(addedGame);

            // Act
            var result = await _service.AddAsync(game);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(addedGame.Id, result.Id);
            Assert.Equal(addedGame.Title, result.Title);
            _mockRepository.Verify(repo => repo.AddAsync(game), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateGameAndReturnIt()
        {
            // Arrange
            var game = new Game { Id = Guid.NewGuid(), Title = "Updated Game", Price = 79.99m };

            _mockRepository.Setup(repo => repo.UpdateAsync(game))
                .ReturnsAsync(game);

            // Act
            var result = await _service.UpdateAsync(game);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(game.Id, result.Id);
            Assert.Equal(game.Title, result.Title);
            Assert.Equal(game.Price, result.Price);
            _mockRepository.Verify(repo => repo.UpdateAsync(game), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenGameDeleted()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            _mockRepository.Setup(repo => repo.DeleteAsync(gameId))
                .ReturnsAsync(true);

            // Act
            var result = await _service.DeleteAsync(gameId);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(repo => repo.DeleteAsync(gameId), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenGameNotFound()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            _mockRepository.Setup(repo => repo.DeleteAsync(gameId))
                .ReturnsAsync(false);

            // Act
            var result = await _service.DeleteAsync(gameId);

            // Assert
            Assert.False(result);
            _mockRepository.Verify(repo => repo.DeleteAsync(gameId), Times.Once);
        }
    }
}
