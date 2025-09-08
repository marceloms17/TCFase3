using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Users.Api.Controllers;
using Users.Application.DTOs;
using Users.Domain.Services;
using Xunit;

namespace Users.Tests.Controllers
{
    public class AdminControllerTests
    {
        private readonly Mock<IUserService> _userServiceMock;
        private readonly AdminController _controller;

        public AdminControllerTests()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new AdminController(_userServiceMock.Object);
        }

        [Fact(DisplayName = "Deve retornar NoContent ao bloquear um usuário")]
        public async Task DeveRetornarNoContent_QuandoBloquearUsuario()
        {
            // Arrange
            var request = new BlockUserRequest { UserId = Guid.NewGuid(), EnableBlocking = true };
            _userServiceMock.Setup(x => x.BlockUserAsync(request.UserId, request.EnableBlocking)).Returns(Task.CompletedTask);

            // Act
            var resultado = await _controller.BlockUser(request);

            // Assert
            Assert.IsType<NoContentResult>(resultado);
        }

        [Fact(DisplayName = "Deve retornar NoContent ao deletar um usuário")]
        public async Task DeveRetornarNoContent_QuandoDeletarUsuario()
        {
            // Arrange
            var request = new DeleteUserRequest { UserId = Guid.NewGuid() };
            _userServiceMock.Setup(x => x.DeleteAsync(request.UserId)).Returns(Task.CompletedTask);

            // Act
            var resultado = await _controller.DeleteUser(request);

            // Assert
            Assert.IsType<NoContentResult>(resultado);
        }
    }
}
