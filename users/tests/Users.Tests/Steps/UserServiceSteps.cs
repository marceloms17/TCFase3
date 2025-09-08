using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Users.Application.Services;
using Users.Domain.Entities;
using Users.Domain.Repositories;
using Xunit;

namespace Users.Tests.Steps
{
    [Binding]
    public class UserServiceSteps
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly UserService _service;
        private List<User> _expectedUsers;
        private User _user;
        private User _returnedUser;
        private IEnumerable<User> _returnedUsers;
        private bool _deleteResult;

        public UserServiceSteps()
        {
            _mockRepository = new Mock<IUserRepository>();
            _service = new UserService(_mockRepository.Object);
        }

        [Given(@"que existem usuários cadastrados")]
        public void GivenQueExistemUsuariosCadastrados()
        {
            _expectedUsers = new List<User>
            {
                new User { Id = Guid.NewGuid(), Username = "user1", Email = "user1@example.com" },
                new User { Id = Guid.NewGuid(), Username = "user2", Email = "user2@example.com" }
            };

            _mockRepository.Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(_expectedUsers);
        }

        [When(@"o serviço requisita todos os usuários")]
        public async Task WhenOServicoRequisitaTodosOsUsuarios()
        {
            _returnedUsers = await _service.GetAllAsync();
        }

        [Then(@"o sistema deve retornar a lista com todos os usuários")]
        public void ThenOSistemaDeveRetornarAListaComTodosOsUsuarios()
        {
            Assert.Equal(_expectedUsers.Count, _returnedUsers.Count());
            Assert.Equal(_expectedUsers, _returnedUsers);
        }

        [Given(@"que existe um usuário com ID válido")]
        public void GivenQueExisteUmUsuarioComIDValido()
        {
            var userId = Guid.NewGuid();
            _user = new User { Id = userId, Username = "testuser", Email = "test@example.com" };

            _mockRepository.Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync(_user);
        }

        [When(@"o serviço requisita o usuário por ID")]
        public async Task WhenOServicoRequisitaOUsuarioPorID()
        {
            _returnedUser = await _service.GetByIdAsync(_user.Id);
        }

        [Then(@"o sistema deve retornar o usuário correspondente")]
        public void ThenOSistemaDeveRetornarOUsuarioCorrespondente()
        {
            Assert.NotNull(_returnedUser);
            Assert.Equal(_user.Id, _returnedUser.Id);
            Assert.Equal(_user.Username, _returnedUser.Username);
        }

        [Given(@"que um usuário novo foi criado")]
        public void GivenQueUmUsuarioNovoFoiCriado()
        {
            _user = new User { Username = "newuser", Email = "newuser@example.com" };
            var addedUser = new User { Id = Guid.NewGuid(), Username = "newuser", Email = "newuser@example.com" };

            _mockRepository.Setup(repo => repo.AddAsync(_user))
                .ReturnsAsync(addedUser);
        }

        [When(@"o serviço adiciona o usuário")]
        public async Task WhenOServicoAdicionaOUsuario()
        {
            _returnedUser = await _service.AddAsync(_user);
        }

        [Then(@"o repositório deve ser chamado para adicionar o usuário")]
        public void ThenORepositorioDeveSerChamadoParaAdicionarOUsuario()
        {
            _mockRepository.Verify(repo => repo.AddAsync(_user), Times.Once);
            Assert.NotNull(_returnedUser);
        }

        [Given(@"que um usuário já existente foi alterado")]
        public void GivenQueUmUsuarioJaExistenteFoiAlterado()
        {
            _user = new User { Id = Guid.NewGuid(), Username = "updateduser", Email = "updated@example.com" };

            _mockRepository.Setup(repo => repo.UpdateAsync(_user))
                .ReturnsAsync(_user);
        }

        [When(@"o serviço atualiza o usuário")]
        public async Task WhenOServicoAtualizaOUsuario()
        {
            _returnedUser = await _service.UpdateAsync(_user);
        }

        [Then(@"o repositório deve ser chamado para atualizar o usuário")]
        public void ThenORepositorioDeveSerChamadoParaAtualizarOUsuario()
        {
            _mockRepository.Verify(repo => repo.UpdateAsync(_user), Times.Once);
            Assert.NotNull(_returnedUser);
            Assert.Equal(_user.Id, _returnedUser.Id);
        }

        [Given(@"que existe um usuário com ID válido para exclusão")]
        public void GivenQueExisteUmUsuarioComIDValidoParaExclusao()
        {
            _user = new User { Id = Guid.NewGuid(), Username = "deleteuser", Email = "delete@example.com" };

            _mockRepository.Setup(repo => repo.DeleteAsync(_user.Id))
                .ReturnsAsync(true);
        }

        [When(@"o serviço exclui o usuário")]
        public async Task WhenOServicoExcluiOUsuario()
        {
            _deleteResult = await _service.DeleteAsync(_user.Id);
        }

        [Then(@"o repositório deve ser chamado para excluir o usuário")]
        public void ThenORepositorioDeveSerChamadoParaExcluirOUsuario()
        {
            _mockRepository.Verify(repo => repo.DeleteAsync(_user.Id), Times.Once);
            Assert.True(_deleteResult);
        }
    }
}
