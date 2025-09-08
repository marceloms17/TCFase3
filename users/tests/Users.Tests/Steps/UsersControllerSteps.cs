using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Users.Api.Controllers;
using Users.Application.Services;
using Users.Domain.Entities;
using Xunit;

namespace Users.Tests.Steps
{
    [Binding]
    public class UsersControllerSteps
    {
        private readonly Mock<IUserService> _mockService;
        private readonly UsersController _controller;
        private ActionResult<IEnumerable<User>> _getAllResult;
        private ActionResult<User> _getByIdResult;
        private ActionResult<User> _createResult;
        private ActionResult<User> _updateResult;
        private ActionResult _deleteResult;
        private List<User> _users;
        private User _user;
        private Guid _userId;

        public UsersControllerSteps()
        {
            _mockService = new Mock<IUserService>();
            _controller = new UsersController(_mockService.Object);
        }

        [Given(@"que o serviço retorna todos os usuários")]
        public void GivenQueOServicoRetornaTodosOsUsuarios()
        {
            _users = new List<User>
            {
                new User { Id = Guid.NewGuid(), Username = "user1", Email = "user1@example.com" },
                new User { Id = Guid.NewGuid(), Username = "user2", Email = "user2@example.com" }
            };

            _mockService.Setup(service => service.GetAllAsync())
                .ReturnsAsync(_users);
        }

        [When(@"o controller busca todos os usuários")]
        public async Task WhenOControllerBuscaTodosOsUsuarios()
        {
            _getAllResult = await _controller.GetAll();
        }

        [Then(@"deve retornar status 200 e a lista de usuários")]
        public void ThenDeveRetornarStatus200EAListaDeUsuarios()
        {
            var okResult = Assert.IsType<OkObjectResult>(_getAllResult.Result);
            var returnedUsers = Assert.IsAssignableFrom<IEnumerable<User>>(okResult.Value);
            Assert.Equal(_users.Count, returnedUsers.Count());
        }

        [Given(@"que o serviço retorna um usuário com ID válido")]
        public void GivenQueOServicoRetornaUmUsuarioComIDValido()
        {
            _userId = Guid.NewGuid();
            _user = new User { Id = _userId, Username = "testuser", Email = "test@example.com" };

            _mockService.Setup(service => service.GetByIdAsync(_userId))
                .ReturnsAsync(_user);
        }

        [When(@"o controller busca o usuário por ID")]
        public async Task WhenOControllerBuscaOUsuarioPorID()
        {
            _getByIdResult = await _controller.GetById(_userId);
        }

        [Then(@"deve retornar status 200 e o usuário correto")]
        public void ThenDeveRetornarStatus200EOUsuarioCorreto()
        {
            var okResult = Assert.IsType<OkObjectResult>(_getByIdResult.Result);
            var returnedUser = Assert.IsType<User>(okResult.Value);
            Assert.Equal(_user.Id, returnedUser.Id);
            Assert.Equal(_user.Username, returnedUser.Username);
        }

        [Given(@"que o serviço não encontra um usuário com ID inválido")]
        public void GivenQueOServicoNaoEncontraUmUsuarioComIDInvalido()
        {
            _userId = Guid.NewGuid();
            _mockService.Setup(service => service.GetByIdAsync(_userId))
                .ReturnsAsync((User)null);
        }

        [Then(@"deve retornar status 404 para usuário não encontrado")]
        public void ThenDeveRetornarStatus404ParaUsuarioNaoEncontrado()
        {
            Assert.IsType<NotFoundResult>(_getByIdResult.Result);
        }

        [Given(@"que tenho um novo usuário para adicionar")]
        public void GivenQueTenhoUmNovoUsuarioParaAdicionar()
        {
            _user = new User { Username = "newuser", Email = "newuser@example.com" };
            var addedUser = new User { Id = Guid.NewGuid(), Username = "newuser", Email = "newuser@example.com" };

            _mockService.Setup(service => service.AddAsync(_user))
                .ReturnsAsync(addedUser);
        }

        [When(@"o controller cria o usuário")]
        public async Task WhenOControllerCriaOUsuario()
        {
            _createResult = await _controller.Create(_user);
        }

        [Then(@"deve retornar status 201 Created e o usuário criado")]
        public void ThenDeveRetornarStatus201CreatedEOUsuarioCriado()
        {
            var createdResult = Assert.IsType<CreatedAtActionResult>(_createResult.Result);
            var returnedUser = Assert.IsType<User>(createdResult.Value);
            Assert.Equal(_user.Username, returnedUser.Username);
        }

        [Given(@"que tenho um usuário existente para atualizar")]
        public void GivenQueTenhoUmUsuarioExistenteParaAtualizar()
        {
            _userId = Guid.NewGuid();
            _user = new User { Id = _userId, Username = "updateduser", Email = "updated@example.com" };

            _mockService.Setup(service => service.GetByIdAsync(_userId))
                .ReturnsAsync(_user);
            
            _mockService.Setup(service => service.UpdateAsync(_user))
                .ReturnsAsync(_user);
        }

        [When(@"o controller atualiza o usuário")]
        public async Task WhenOControllerAtualizaOUsuario()
        {
            _updateResult = await _controller.Update(_userId, _user);
        }

        [Then(@"deve retornar status 200 e o usuário atualizado")]
        public void ThenDeveRetornarStatus200EOUsuarioAtualizado()
        {
            var okResult = Assert.IsType<OkObjectResult>(_updateResult.Result);
            var returnedUser = Assert.IsType<User>(okResult.Value);
            Assert.Equal(_user.Id, returnedUser.Id);
            Assert.Equal(_user.Username, returnedUser.Username);
        }

        [Given(@"que tenho um usuário existente para excluir")]
        public void GivenQueTenhoUmUsuarioExistenteParaExcluir()
        {
            _userId = Guid.NewGuid();
            _user = new User { Id = _userId, Username = "deleteuser", Email = "delete@example.com" };

            _mockService.Setup(service => service.GetByIdAsync(_userId))
                .ReturnsAsync(_user);
            
            _mockService.Setup(service => service.DeleteAsync(_userId))
                .ReturnsAsync(true);
        }

        [When(@"o controller exclui o usuário")]
        public async Task WhenOControllerExcluiOUsuario()
        {
            _deleteResult = await _controller.Delete(_userId);
        }

        [Then(@"deve retornar status 204 NoContent para exclusão")]
        public void ThenDeveRetornarStatus204NoContentParaExclusao()
        {
            Assert.IsType<NoContentResult>(_deleteResult);
        }
    }
}
