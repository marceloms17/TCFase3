using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading.Tasks;
using Users.Api.Controllers;
using Users.Application.Abstractions;
using Users.Application.DTOs;
using Users.Domain.Services;
using Xunit;

namespace Users.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthenticationService> _authServiceMock;
        private readonly Mock<IUserService> _userServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthenticationService>();
            _userServiceMock = new Mock<IUserService>();
            _controller = new AuthController(_authServiceMock.Object, _userServiceMock.Object);
        }

        [Fact(DisplayName = "Deve retornar token quando login for válido")]
        public async Task DeveRetornarToken_QuandoLoginForValido()
        {
            // Arrange
            var loginRequest = new LoginRequest { Email = "teste@teste.com", Password = "Teste@123" };
            var authResult = new AuthResult
            {
                IsSuccess = true,
                Response = new AuthResponse
                {
                    Token = "fake-jwt-token",
                    ExpiresIn = 3600
                }
            };

            _authServiceMock
                .Setup(x => x.LoginAsync(loginRequest))
                .ReturnsAsync(authResult);

            // Act
            var result = await _controller.Login(loginRequest);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(authResult.Response, okResult.Value);
        }

        [Fact(DisplayName = "Deve retornar BadRequest quando login for inválido")]
        public async Task DeveRetornarBadRequest_QuandoLoginForInvalido()
        {
            // Arrange
            var loginRequest = new LoginRequest { Email = "inexistente@teste.com", Password = "Senha123" };
            var authResult = new AuthResult
            {
                IsSuccess = false,
                ErrorMessage = "Credenciais inválidas"
            };

            _authServiceMock
                .Setup(x => x.LoginAsync(loginRequest))
                .ReturnsAsync(authResult);

            // Act
            var result = await _controller.Login(loginRequest);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }

        [Fact(DisplayName = "Deve retornar Ok ao registrar um usuário")]
        public async Task DeveRetornarOk_QuandoRegistrarUsuario()
        {
            // Arrange
            var registerRequest = new CreateUserRequest
            {
                Email = "novo@teste.com",
                Password = "Senha@123",
                NickName = "novouser"
            };

            _userServiceMock
                .Setup(x => x.CreateAsync(registerRequest))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Register(registerRequest);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}
