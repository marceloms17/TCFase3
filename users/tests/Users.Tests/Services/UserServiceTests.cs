using AutoMapper;
using Moq;
using System;
using System.Threading.Tasks;
using Users.Application.DTOs;
using Users.Application.Services;
using Users.Domain.Entities;
using Users.Domain.Repositories;
using Xunit;

namespace Users.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UserService _service;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new UserService(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnUserResponse_WhenUserExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, FirstName = "John", LastName = "Doe" };
            var userResponse = new UserResponse { Id = userId, FirstName = "John", LastName = "Doe" };

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync(user);

            _mockMapper.Setup(mapper => mapper.Map<UserResponse>(user))
                .Returns(userResponse);

            // Act
            var result = await _service.GetByIdAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.Id);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("Doe", result.LastName);
        }

        [Fact]
        public async Task GetByEmailAsync_ShouldReturnUserResponse_WhenUserExists()
        {
            // Arrange
            var userEmail = "john.doe@example.com";
            var user = new User { Id = Guid.NewGuid(), Email = userEmail, FirstName = "John", LastName = "Doe" };
            var userResponse = new UserResponse { Id = user.Id, Email = userEmail, FirstName = "John", LastName = "Doe" };

            _mockRepository.Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync(user);

            _mockMapper.Setup(mapper => mapper.Map<UserResponse>(user))
                .Returns(userResponse);

            // Act
            var result = await _service.GetByEmailAsync(userEmail);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userEmail, result.Email);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("Doe", result.LastName);
        }

        [Fact]
        public async Task GetByNickNameAsync_ShouldReturnUserResponse_WhenUserExists()
        {
            // Arrange
            var nickName = "johndoe";
            var user = new User { Id = Guid.NewGuid(), NickName = nickName, FirstName = "John", LastName = "Doe" };
            var userResponse = new UserResponse { Id = user.Id, NickName = nickName, FirstName = "John", LastName = "Doe" };

            _mockRepository.Setup(repo => repo.GetByNickNameAsync(nickName))
                .ReturnsAsync(user);

            _mockMapper.Setup(mapper => mapper.Map<UserResponse>(user))
                .Returns(userResponse);

            // Act
            var result = await _service.GetByNickNameAsync(nickName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(nickName, result.NickName);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("Doe", result.LastName);
        }

        [Fact]
        public async Task CreateAsync_ShouldCallRepository()
        {
            // Arrange
            var createRequest = new CreateUserRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Password = "P@ssw0rd"
            };

            var user = new User { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com" };

            _mockMapper.Setup(mapper => mapper.Map<User>(createRequest))
                .Returns(user);

            // Act
            await _service.CreateAsync(createRequest);

            // Assert
            _mockRepository.Verify(repo => repo.CreateAsync(user, createRequest.Password), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateUser_WhenUserExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var updateRequest = new UpdateUserRequest
            {
                Id = userId,
                FirstName = "John",
                LastName = "Updated"
            };

            var existingUser = new User
            {
                Id = userId,
                FirstName = "John",
                LastName = "Doe"
            };

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);

            // Act
            await _service.UpdateAsync(updateRequest);

            // Assert
            _mockMapper.Verify(mapper => mapper.Map(updateRequest, existingUser), Times.Once);
            _mockRepository.Verify(repo => repo.UpdateAsync(existingUser), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenUserDoesNotExist()
        {
            // Arrange
            var updateRequest = new UpdateUserRequest
            {
                Id = Guid.NewGuid(),
                FirstName = "John",
                LastName = "Updated"
            };

            _mockRepository.Setup(repo => repo.GetByIdAsync(updateRequest.Id))
                .ReturnsAsync((User)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.UpdateAsync(updateRequest));
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepository_WhenUserExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId };

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            await _service.DeleteAsync(userId);

            // Assert
            _mockRepository.Verify(repo => repo.DeleteAsync(user), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowException_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync((User)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.DeleteAsync(userId));
        }

        [Fact]
        public async Task BlockUserAsync_ShouldCallRepository_WhenUserExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId };
            var enableBlocking = true;

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            await _service.BlockUserAsync(userId, enableBlocking);

            // Assert
            _mockRepository.Verify(repo => repo.BlockUserAsync(user, enableBlocking), Times.Once);
        }

        [Fact]
        public async Task BlockUserAsync_ShouldThrowException_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var enableBlocking = true;

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync((User)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.BlockUserAsync(userId, enableBlocking));
        }
    }
}
