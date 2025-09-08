using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Users.Application.Dtos;
using Users.Application.Services;
using Users.Domain.Entities;
using Xunit;

namespace Users.Tests.Steps
{
    [Binding]
    public class AuthenticationServiceSteps
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<IJwtTokenService> _mockJwtTokenService;
        private readonly AuthenticationService _service;
        private readonly RegisterDto _registerDto;
        private readonly LoginDto _loginDto;
        private ApplicationUser _applicationUser;
        private string _token;
        private IdentityResult _identityResult;
        private AuthResponseDto _authResponseDto;
        private bool _signInResult;

        public AuthenticationServiceSteps()
        {
            // Setup Mock UserManager
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null, null, null, null, null, null, null, null);

            _mockConfiguration = new Mock<IConfiguration>();
            _mockJwtTokenService = new Mock<IJwtTokenService>();
            _service = new AuthenticationService(
                _mockUserManager.Object,
                _mockConfiguration.Object,
                _mockJwtTokenService.Object);

            _registerDto = new RegisterDto
            {
                UserName = "newuser",
                Email = "newuser@example.com",
                Password = "Password123!"
            };

            _loginDto = new LoginDto
            {
                UserName = "existinguser",
                Password = "Password123!"
            };

            _applicationUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "existinguser",
                Email = "existing@example.com"
            };

            _token = "sample-jwt-token";
        }

        [Given(@"que tenho dados válidos de registro")]
        public void GivenQueTenhoDadosValidosDeRegistro()
        {
            _identityResult = IdentityResult.Success;

            _mockUserManager.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), _registerDto.Password))
                .ReturnsAsync(_identityResult);
            
            _mockUserManager.Setup(m => m.FindByNameAsync(_registerDto.UserName))
                .ReturnsAsync((ApplicationUser)null);

            _mockJwtTokenService.Setup(s => s.GenerateToken(It.IsAny<ApplicationUser>()))
                .Returns(_token);
        }

        [When(@"o serviço de autenticação registra o usuário")]
        public async Task WhenOServicoDeAutenticacaoRegistraOUsuario()
        {
            _authResponseDto = await _service.RegisterAsync(_registerDto);
        }

        [Then(@"deve retornar um token JWT e sucesso")]
        public void ThenDeveRetornarUmTokenJWTESucesso()
        {
            Assert.NotNull(_authResponseDto);
            Assert.True(_authResponseDto.IsSuccess);
            Assert.Equal(_token, _authResponseDto.Token);
            Assert.Null(_authResponseDto.Error);
        }

        [Given(@"que o usuário já está registrado")]
        public void GivenQueOUsuarioJaEstaRegistrado()
        {
            _mockUserManager.Setup(m => m.FindByNameAsync(_registerDto.UserName))
                .ReturnsAsync(_applicationUser);
        }

        [Then(@"deve retornar erro de usuário já existente")]
        public void ThenDeveRetornarErroDeUsuarioJaExistente()
        {
            Assert.NotNull(_authResponseDto);
            Assert.False(_authResponseDto.IsSuccess);
            Assert.Null(_authResponseDto.Token);
            Assert.NotNull(_authResponseDto.Error);
        }

        [Given(@"que tenho credenciais válidas para login")]
        public void GivenQueTenhoCredenciaisValidasParaLogin()
        {
            _signInResult = true;

            _mockUserManager.Setup(m => m.FindByNameAsync(_loginDto.UserName))
                .ReturnsAsync(_applicationUser);
            
            _mockUserManager.Setup(m => m.CheckPasswordAsync(_applicationUser, _loginDto.Password))
                .ReturnsAsync(_signInResult);

            _mockJwtTokenService.Setup(s => s.GenerateToken(_applicationUser))
                .Returns(_token);
        }

        [When(@"o serviço de autenticação realiza o login")]
        public async Task WhenOServicoDeAutenticacaoRealizaOLogin()
        {
            _authResponseDto = await _service.LoginAsync(_loginDto);
        }

        [Then(@"deve retornar um token JWT e indicar login bem-sucedido")]
        public void ThenDeveRetornarUmTokenJWTEIndicarLoginBemSucedido()
        {
            Assert.NotNull(_authResponseDto);
            Assert.True(_authResponseDto.IsSuccess);
            Assert.Equal(_token, _authResponseDto.Token);
            Assert.Null(_authResponseDto.Error);
        }

        [Given(@"que tenho credenciais inválidas para login")]
        public void GivenQueTenhoCredenciaisInvalidasParaLogin()
        {
            _signInResult = false;

            _mockUserManager.Setup(m => m.FindByNameAsync(_loginDto.UserName))
                .ReturnsAsync(_applicationUser);
            
            _mockUserManager.Setup(m => m.CheckPasswordAsync(_applicationUser, _loginDto.Password))
                .ReturnsAsync(_signInResult);
        }

        [Then(@"deve retornar erro de credenciais inválidas")]
        public void ThenDeveRetornarErroDeCredenciaisInvalidas()
        {
            Assert.NotNull(_authResponseDto);
            Assert.False(_authResponseDto.IsSuccess);
            Assert.Null(_authResponseDto.Token);
            Assert.NotNull(_authResponseDto.Error);
        }
    }
}
