using AutoMapper;
using Games.Api.Controllers;
using Games.Application.DTOs;
using Games.Domain.Entities;
using Games.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Games.Tests.Controllers
{
    public class GamesControllerTests
    {
        private readonly Mock<IGameService> _mockService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GamesController _controller;

        public GamesControllerTests()
        {
            _mockService = new Mock<IGameService>();
            _mockMapper = new Mock<IMapper>();
            _controller = new GamesController(_mockService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResult_WithGameResponses()
        {
            // Arrange
            var games = new List<Game>
            {
                new Game { Id = Guid.NewGuid(), Title = "Game 1" },
                new Game { Id = Guid.NewGuid(), Title = "Game 2" }
            };

            var gameResponses = new List<GameResponse>
            {
                new GameResponse { Id = games[0].Id, Title = games[0].Title },
                new GameResponse { Id = games[1].Id, Title = games[1].Title }
            };

            _mockService.Setup(service => service.GetAllAsync())
                .ReturnsAsync(games);

            _mockMapper.Setup(mapper => mapper.Map<IEnumerable<GameResponse>>(games))
                .Returns(gameResponses);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedGames = Assert.IsAssignableFrom<IEnumerable<GameResponse>>(okResult.Value);
            Assert.Equal(2, returnedGames.Count());
        }

        [Fact]
        public async Task GetById_ShouldReturnOkResult_WhenGameExists()
        {
            // Arrange
            var gameId = Guid.NewGuid();
            var game = new Game { Id = gameId, Title = "Test Game" };
            var gameResponse = new GameResponse { Id = gameId, Title = "Test Game" };

            _mockService.Setup(service => service.GetByIdAsync(gameId))
                .ReturnsAsync(game);

            _mockMapper.Setup(mapper => mapper.Map<GameResponse>(game))
                .Returns(gameResponse);

            // Act
            var result = await _controller.GetById(gameId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedGame = Assert.IsType<GameResponse>(okResult.Value);
            Assert.Equal(gameId, returnedGame.Id);
            Assert.Equal("Test Game", returnedGame.Title);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenGameDoesNotExist()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            _mockService.Setup(service => service.GetByIdAsync(gameId))
                .ReturnsAsync((Game)null);

            // Act
            var result = await _controller.GetById(gameId);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction_WhenSuccessful()
        {
            // Arrange
            var createRequest = new CreateGameRequest { Title = "New Game", Price = 59.99m };
            var game = new Game { Title = "New Game", Price = 59.99m };
            var createdGame = new Game { Id = Guid.NewGuid(), Title = "New Game", Price = 59.99m };
            var gameResponse = new GameResponse { Id = createdGame.Id, Title = "New Game", Price = 59.99m };

            _mockMapper.Setup(mapper => mapper.Map<Game>(createRequest))
                .Returns(game);

            _mockService.Setup(service => service.AddAsync(game))
                .ReturnsAsync(createdGame);

            _mockMapper.Setup(mapper => mapper.Map<GameResponse>(createdGame))
                .Returns(gameResponse);

            // Act
            var result = await _controller.Create(createRequest);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(GamesController.GetById), createdAtActionResult.ActionName);
            Assert.Equal(createdGame.Id, createdAtActionResult.RouteValues["id"]);
            var returnedResponse = Assert.IsType<GameResponse>(createdAtActionResult.Value);
            Assert.Equal(createdGame.Id, returnedResponse.Id);
        }

        [Fact]
        public async Task Update_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var gameId = Guid.NewGuid();
            var updateRequest = new UpdateGameRequest { Title = "Updated Game", Price = 69.99m };
            var existingGame = new Game { Id = gameId, Title = "Original Game", Price = 59.99m };
            var updatedGame = new Game { Id = gameId, Title = "Updated Game", Price = 69.99m, UpdatedAt = DateTime.UtcNow };

            _mockService.Setup(service => service.GetByIdAsync(gameId))
                .ReturnsAsync(existingGame);

            _mockMapper.Setup(mapper => mapper.Map(updateRequest, existingGame))
                .Returns(existingGame);

            _mockService.Setup(service => service.UpdateAsync(existingGame))
                .ReturnsAsync(updatedGame);

            // Act
            var result = await _controller.Update(gameId, updateRequest);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_ShouldReturnNotFound_WhenGameDoesNotExist()
        {
            // Arrange
            var gameId = Guid.NewGuid();
            var updateRequest = new UpdateGameRequest { Title = "Updated Game" };

            _mockService.Setup(service => service.GetByIdAsync(gameId))
                .ReturnsAsync((Game)null);

            // Act
            var result = await _controller.Update(gameId, updateRequest);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            _mockService.Setup(service => service.DeleteAsync(gameId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(gameId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNotFound_WhenGameDoesNotExist()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            _mockService.Setup(service => service.DeleteAsync(gameId))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Delete(gameId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
