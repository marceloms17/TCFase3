using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Users.Api.Controllers;
using Users.Application.Abstractions;
using Users.Application.DTOs;
using Xunit;

namespace Users.Tests.Steps
{
    [Binding]
    public class AuthControllerSteps
    {
        private readonly Mock<IAuthenticationService> _authServiceMock;
        private readonly Mock<IUserService> _userServiceMock;
        private readonly AuthController _controller;
        private LoginRequest _loginRequest;
        private IActionResult _result;

        public AuthControllerSteps()
        {
            _authServiceMock = new Mock<IAuthenticationService>();
            _userServiceMock = new Mock<IUserService>();
            _controller = new AuthController(_authServiceMock.Object, _userServiceMock.Object);
        }

        [Given(@"que existe um usuário com e-mail e senha válidos")]
        public void GivenQueExisteUmUsuarioComEMailESenhaValidos()
        {
            _loginRequest = new LoginRequest { Email = "teste@teste.com", Password = "Teste@123" };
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
                .Setup(x => x.LoginAsync(_loginRequest))
                .ReturnsAsync(authResult);
        }

        [Given(@"que o e-mail informado não está cadastrado")]
        public void GivenQueOEMailInformadoNaoEstaCadastrado()
        {
            _loginRequest = new LoginRequest { Email = "inexistente@teste.com", Password = "Senha123" };
            var authResult = new AuthResult
            {
                IsSuccess = false,
                ErrorMessage = "Credenciais inválidas"
            };

            _authServiceMock
                .Setup(x => x.LoginAsync(_loginRequest))
                .ReturnsAsync(authResult);
        }

        [Given(@"que o e-mail está correto mas a senha está errada")]
        public void GivenQueOEMailEstaCorretoMasASenhaEstaErrada()
        {
            _loginRequest = new LoginRequest { Email = "teste@teste.com", Password = "SenhaErrada" };
            var authResult = new AuthResult
            {
                IsSuccess = false,
                ErrorMessage = "Credenciais inválidas"
            };

            _authServiceMock
                .Setup(x => x.LoginAsync(_loginRequest))
                .ReturnsAsync(authResult);
        }

        [When(@"o usuário realiza login")]
        public async Task WhenOUsuarioRealizaLogin()
        {
            _result = await _controller.Login(_loginRequest);
        }

        [Then(@"o sistema deve retornar um token")]
        public void ThenOSistemaDeveRetornarUmToken()
        {
            var okResult = Assert.IsType<OkObjectResult>(_result);
            var authResponse = Assert.IsType<AuthResponse>(okResult.Value);
            Assert.NotNull(authResponse.Token);
        }

        [Then(@"o sistema deve retornar Unauthorized")]
        public void ThenOSistemaDeveRetornarUnauthorized()
        {
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(_result);
            Assert.NotNull(badRequestResult.Value);
        }
    }
}
