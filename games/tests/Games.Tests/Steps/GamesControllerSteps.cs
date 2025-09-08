using Games.Api.Controllers;
using Games.Application.Services;
using Games.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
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
    public class GamesControllerSteps
    {
        private readonly Mock<IGameService> _mockService;
        private readonly GamesController _controller;
        private ActionResult<IEnumerable<Game>> _getAllResult;
        private ActionResult<Game> _getByIdResult;
        private ActionResult<Game> _createResult;
        private ActionResult<Game> _updateResult;
        private ActionResult _deleteResult;
        private List<Game> _games;
        private Game _game;
        private Guid _gameId;

        public GamesControllerSteps()
        {
            _mockService = new Mock<IGameService>();
            _controller = new GamesController(_mockService.Object);
        }

        [Given(@"que o serviço retorna todos os jogos")]
        public void GivenQueOServicoRetornaTodosOsJogos()
        {
            _games = new List<Game>
            {
                new Game { Id = Guid.NewGuid(), Title = "Game 1", Price = 59.99m },
                new Game { Id = Guid.NewGuid(), Title = "Game 2", Price = 49.99m }
            };

            _mockService.Setup(service => service.GetAllAsync())
                .ReturnsAsync(_games);
        }

        [When(@"o controller busca todos os jogos")]
        public async Task WhenOControllerBuscaTodosOsJogos()
        {
            _getAllResult = await _controller.GetAll();
        }

        [Then(@"deve retornar status 200 e a lista de jogos")]
        public void ThenDeveRetornarStatus200EAListaDeJogos()
        {
            var okResult = Assert.IsType<OkObjectResult>(_getAllResult.Result);
            var returnedGames = Assert.IsAssignableFrom<IEnumerable<Game>>(okResult.Value);
            Assert.Equal(_games.Count, returnedGames.Count());
        }

        [Given(@"que o serviço retorna um jogo com ID válido")]
        public void GivenQueOServicoRetornaUmJogoComIDValido()
        {
            _gameId = Guid.NewGuid();
            _game = new Game { Id = _gameId, Title = "Test Game", Price = 59.99m };

            _mockService.Setup(service => service.GetByIdAsync(_gameId))
                .ReturnsAsync(_game);
        }

        [When(@"o controller busca o jogo por ID")]
        public async Task WhenOControllerBuscaOJogoPorID()
        {
            _getByIdResult = await _controller.GetById(_gameId);
        }

        [Then(@"deve retornar status 200 e o jogo correto")]
        public void ThenDeveRetornarStatus200EOJogoCorreto()
        {
            var okResult = Assert.IsType<OkObjectResult>(_getByIdResult.Result);
            var returnedGame = Assert.IsType<Game>(okResult.Value);
            Assert.Equal(_game.Id, returnedGame.Id);
            Assert.Equal(_game.Title, returnedGame.Title);
        }

        [Given(@"que o serviço não encontra um jogo com ID inválido")]
        public void GivenQueOServicoNaoEncontraUmJogoComIDInvalido()
        {
            _gameId = Guid.NewGuid();
            _mockService.Setup(service => service.GetByIdAsync(_gameId))
                .ReturnsAsync((Game)null);
        }

        [Then(@"deve retornar status 404 NotFound")]
        public void ThenDeveRetornarStatus404NotFound()
        {
            Assert.IsType<NotFoundResult>(_getByIdResult.Result);
        }

        [Given(@"que tenho um novo jogo para adicionar")]
        public void GivenQueTenhoUmNovoJogoParaAdicionar()
        {
            _game = new Game { Title = "New Game", Price = 69.99m };
            var addedGame = new Game { Id = Guid.NewGuid(), Title = "New Game", Price = 69.99m };

            _mockService.Setup(service => service.AddAsync(_game))
                .ReturnsAsync(addedGame);
        }

        [When(@"o controller cria o jogo")]
        public async Task WhenOControllerCriaOJogo()
        {
            _createResult = await _controller.Create(_game);
        }

        [Then(@"deve retornar status 201 Created e o jogo criado")]
        public void ThenDeveRetornarStatus201CreatedEOJogoCriado()
        {
            var createdResult = Assert.IsType<CreatedAtActionResult>(_createResult.Result);
            var returnedGame = Assert.IsType<Game>(createdResult.Value);
            Assert.Equal(_game.Title, returnedGame.Title);
        }

        [Given(@"que tenho um jogo existente para atualizar")]
        public void GivenQueTenhoUmJogoExistenteParaAtualizar()
        {
            _gameId = Guid.NewGuid();
            _game = new Game { Id = _gameId, Title = "Updated Game", Price = 79.99m };

            _mockService.Setup(service => service.GetByIdAsync(_gameId))
                .ReturnsAsync(_game);
            
            _mockService.Setup(service => service.UpdateAsync(_game))
                .ReturnsAsync(_game);
        }

        [When(@"o controller atualiza o jogo")]
        public async Task WhenOControllerAtualizaOJogo()
        {
            _updateResult = await _controller.Update(_gameId, _game);
        }

        [Then(@"deve retornar status 200 e o jogo atualizado")]
        public void ThenDeveRetornarStatus200EOJogoAtualizado()
        {
            var okResult = Assert.IsType<OkObjectResult>(_updateResult.Result);
            var returnedGame = Assert.IsType<Game>(okResult.Value);
            Assert.Equal(_game.Id, returnedGame.Id);
            Assert.Equal(_game.Title, returnedGame.Title);
        }

        [Given(@"que tenho um jogo existente para excluir")]
        public void GivenQueTenhoUmJogoExistenteParaExcluir()
        {
            _gameId = Guid.NewGuid();
            _game = new Game { Id = _gameId, Title = "Game to Delete", Price = 39.99m };

            _mockService.Setup(service => service.GetByIdAsync(_gameId))
                .ReturnsAsync(_game);
            
            _mockService.Setup(service => service.DeleteAsync(_gameId))
                .ReturnsAsync(true);
        }

        [When(@"o controller exclui o jogo")]
        public async Task WhenOControllerExcluiOJogo()
        {
            _deleteResult = await _controller.Delete(_gameId);
        }

        [Then(@"deve retornar status 204 NoContent")]
        public void ThenDeveRetornarStatus204NoContent()
        {
            Assert.IsType<NoContentResult>(_deleteResult);
        }
    }
}
