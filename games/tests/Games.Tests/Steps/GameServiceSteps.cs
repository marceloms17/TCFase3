using Games.Application.Services;
using Games.Domain.Entities;
using Games.Domain.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using Xunit;

namespace Games.Tests.Steps
{
    [Binding]
    public class GameServiceSteps
    {
        private readonly Mock<IGameRepository> _mockRepository;
        private readonly GameService _service;
        private List<Game> _expectedGames;
        private Game _game;
        private Game _returnedGame;
        private IEnumerable<Game> _returnedGames;
        private bool _deleteResult;

        public GameServiceSteps()
        {
            _mockRepository = new Mock<IGameRepository>();
            _service = new GameService(_mockRepository.Object);
        }

        [Given(@"que existem jogos cadastrados")]
        public void GivenQueExistemJogosCadastrados()
        {
            _expectedGames = new List<Game>
            {
                new Game { Id = Guid.NewGuid(), Title = "Game 1", Price = 59.99m },
                new Game { Id = Guid.NewGuid(), Title = "Game 2", Price = 49.99m }
            };

            _mockRepository.Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(_expectedGames);
        }

        [When(@"o serviço requisita todos os jogos")]
        public async Task WhenOServicoRequisitaTodosOsJogos()
        {
            _returnedGames = await _service.GetAllAsync();
        }

        [Then(@"o sistema deve retornar a lista com todos os jogos")]
        public void ThenOSistemaDeveRetornarAListaComTodosOsJogos()
        {
            Assert.Equal(_expectedGames.Count, _returnedGames.Count());
            Assert.Equal(_expectedGames, _returnedGames);
        }

        [Given(@"que existe um jogo com ID válido")]
        public void GivenQueExisteUmJogoComIDValido()
        {
            var gameId = Guid.NewGuid();
            _game = new Game { Id = gameId, Title = "Test Game", Price = 59.99m };

            _mockRepository.Setup(repo => repo.GetByIdAsync(gameId))
                .ReturnsAsync(_game);
        }

        [When(@"o serviço requisita o jogo por ID")]
        public async Task WhenOServicoRequisitaOJogoPorID()
        {
            _returnedGame = await _service.GetByIdAsync(_game.Id);
        }

        [Then(@"o sistema deve retornar o jogo correspondente")]
        public void ThenOSistemaDeveRetornarOJogoCorrespondente()
        {
            Assert.NotNull(_returnedGame);
            Assert.Equal(_game.Id, _returnedGame.Id);
            Assert.Equal(_game.Title, _returnedGame.Title);
        }

        [Given(@"que um jogo novo foi criado")]
        public void GivenQueUmJogoNovoFoiCriado()
        {
            _game = new Game { Title = "New Game", Price = 69.99m };
            var addedGame = new Game { Id = Guid.NewGuid(), Title = "New Game", Price = 69.99m };

            _mockRepository.Setup(repo => repo.AddAsync(_game))
                .ReturnsAsync(addedGame);
        }

        [When(@"o serviço adiciona o jogo")]
        public async Task WhenOServicoAdicionaOJogo()
        {
            _returnedGame = await _service.AddAsync(_game);
        }

        [Then(@"o repositório deve ser chamado para adicionar")]
        public void ThenORepositorioDeveSerChamadoParaAdicionar()
        {
            _mockRepository.Verify(repo => repo.AddAsync(_game), Times.Once);
            Assert.NotNull(_returnedGame);
        }

        [Given(@"que um jogo já existente foi alterado")]
        public void GivenQueUmJogoJaExistenteFoiAlterado()
        {
            _game = new Game { Id = Guid.NewGuid(), Title = "Updated Game", Price = 79.99m };

            _mockRepository.Setup(repo => repo.UpdateAsync(_game))
                .ReturnsAsync(_game);
        }

        [When(@"o serviço atualiza o jogo")]
        public async Task WhenOServicoAtualizaOJogo()
        {
            _returnedGame = await _service.UpdateAsync(_game);
        }

        [Then(@"o repositório deve ser chamado para atualizar")]
        public void ThenORepositorioDeveSerChamadoParaAtualizar()
        {
            _mockRepository.Verify(repo => repo.UpdateAsync(_game), Times.Once);
            Assert.NotNull(_returnedGame);
            Assert.Equal(_game.Id, _returnedGame.Id);
        }

        [Given(@"que existe um jogo com ID válido para exclusão")]
        public void GivenQueExisteUmJogoComIDValidoParaExclusao()
        {
            _game = new Game { Id = Guid.NewGuid(), Title = "Game to Delete", Price = 39.99m };

            _mockRepository.Setup(repo => repo.DeleteAsync(_game.Id))
                .ReturnsAsync(true);
        }

        [When(@"o serviço exclui o jogo")]
        public async Task WhenOServicoExcluiOJogo()
        {
            _deleteResult = await _service.DeleteAsync(_game.Id);
        }

        [Then(@"o repositório deve ser chamado para excluir")]
        public void ThenORepositorioDeveSerChamadoParaExcluir()
        {
            _mockRepository.Verify(repo => repo.DeleteAsync(_game.Id), Times.Once);
            Assert.True(_deleteResult);
        }
    }
}
