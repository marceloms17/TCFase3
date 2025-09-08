using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Users.Api.Controllers;
using Users.Application.DTOs;
using Users.Domain.Services;
using Xunit;

namespace Users.Tests.Steps
{
    [Binding]
    public class AdminControllerSteps
    {
        private readonly Mock<IUserService> _userServiceMock;
        private readonly AdminController _controller;
        private Guid _userId;
        private IActionResult _result;

        public AdminControllerSteps()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new AdminController(_userServiceMock.Object);
            _userId = Guid.NewGuid();
        }

        [Given(@"que existe um usuário válido para ser bloqueado")]
        public void GivenQueExisteUmUsuarioValidoParaSerBloqueado()
        {
            _userServiceMock
                .Setup(x => x.BlockUserAsync(_userId, true))
                .Returns(Task.CompletedTask);
        }

        [When(@"o administrador bloqueia o usuário")]
        public async Task WhenOAdministradorBloqueiaOUsuario()
        {
            var request = new BlockUserRequest { Id = _userId, EnableBlocking = true };
            _result = await _controller.BlockUser(request, CancellationToken.None);
        }

        [Given(@"que existe um usuário válido para ser excluído")]
        public void GivenQueExisteUmUsuarioValidoParaSerExcluido()
        {
            _userServiceMock
                .Setup(x => x.DeleteAsync(_userId))
                .Returns(Task.CompletedTask);
        }

        [When(@"o administrador exclui o usuário")]
        public async Task WhenOAdministradorExcluiOUsuario()
        {
            var request = new DeleteUserRequest { Id = _userId };
            _result = await _controller.DeleteUser(request, CancellationToken.None);
        }

        [Then(@"o sistema deve retornar NoContent")]
        public void ThenOSistemaDeveRetornarNoContent()
        {
            Assert.IsType<NoContentResult>(_result);
        }
    }
}
