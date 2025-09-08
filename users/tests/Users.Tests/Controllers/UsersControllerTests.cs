using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Threading.Tasks;
using Users.Api.Controllers;
using Users.Application.DTOs;
using Users.Domain.Services;
using Xunit;

namespace Users.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _mockService;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mockService = new Mock<IUserService>();
            _controller = new UsersController(_mockService.Object);
        }

        [Fact]
        public async Task GetById_ShouldReturnOkResult_WhenUserExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var userResponse = new UserResponse
            {
                Id = userId,
                FirstName = "John",
                LastName = "Doe"
            };

            _mockService.Setup(service => service.GetByIdAsync(userId))
                .ReturnsAsync(userResponse);

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Equal(userId, returnedUser.Id);
            Assert.Equal("John", returnedUser.FirstName);
            Assert.Equal("Doe", returnedUser.LastName);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _mockService.Setup(service => service.GetByIdAsync(userId))
                .ReturnsAsync((UserResponse)null);

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetById_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _mockService.Setup(service => service.GetByIdAsync(userId))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.GetById(userId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Test exception", badRequestResult.Value);
        }

        [Fact]
        public async Task GetByEmail_ShouldReturnOkResult_WhenUserExists()
        {
            // Arrange
            var email = "john.doe@example.com";
            var userResponse = new UserResponse
            {
                Id = Guid.NewGuid(),
                Email = email,
                FirstName = "John",
                LastName = "Doe"
            };

            _mockService.Setup(service => service.GetByEmailAsync(email))
                .ReturnsAsync(userResponse);

            // Act
            var result = await _controller.GetByEmail(email);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUser = Assert.IsType<UserResponse>(okResult.Value);
            Assert.Equal(email, returnedUser.Email);
            Assert.Equal("John", returnedUser.FirstName);
            Assert.Equal("Doe", returnedUser.LastName);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction_WhenSuccessful()
        {
            // Arrange
            var createRequest = new CreateUserRequest
            {
                Email = "john.doe@example.com",
                FirstName = "John",
                LastName = "Doe",
                Password = "P@ssw0rd"
            };

            // Act
            var result = await _controller.Create(createRequest);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(UsersController.GetByEmail), createdAtActionResult.ActionName);
            Assert.Equal(createRequest.Email, createdAtActionResult.RouteValues["email"]);
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var createRequest = new CreateUserRequest
            {
                Email = "john.doe@example.com",
                FirstName = "John",
                LastName = "Doe",
                Password = "P@ssw0rd"
            };

            _mockService.Setup(service => service.CreateAsync(createRequest))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.Create(createRequest);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Test exception", badRequestResult.Value);
        }

        [Fact]
        public async Task Update_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var updateRequest = new UpdateUserRequest
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Updated"
            };

            // Act
            var result = await _controller.Update(updateRequest);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var updateRequest = new UpdateUserRequest
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Updated"
            };

            _mockService.Setup(service => service.UpdateAsync(updateRequest))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.Update(updateRequest);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Test exception", badRequestResult.Value);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var userId = Guid.NewGuid();

            // Act
            var result = await _controller.Delete(userId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _mockService.Setup(service => service.DeleteAsync(userId))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.Delete(userId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Test exception", badRequestResult.Value);
        }

        [Fact]
        public async Task BlockUser_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var enableBlocking = true;

            // Act
            var result = await _controller.BlockUser(userId, enableBlocking);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task BlockUser_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var enableBlocking = true;

            _mockService.Setup(service => service.BlockUserAsync(userId, enableBlocking))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.BlockUser(userId, enableBlocking);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Test exception", badRequestResult.Value);
        }
    }
}
