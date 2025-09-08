using AutoMapper;
using FluentValidation.Results;
using Games.Application.DTOs;
using Games.Application.Extensions;
using Games.Application.Validations;
using Games.Domain.Entities;
using Games.Domain.Repositories;
using Games.Domain.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Games.Application.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly IMapper _mapper;

        public GameService(IGameRepository gameRepository, IMapper mapper)
        {
            _gameRepository = gameRepository ?? throw new ArgumentNullException(nameof(gameRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<Game>> GetAllAsync()
        {
            return await _gameRepository.GetAllAsync();
        }

        public async Task<Game> GetByIdAsync(Guid id)
        {
            return await _gameRepository.GetByIdAsync(id);
        }

        public async Task<Game> AddAsync(Game game)
        {
            return await _gameRepository.AddAsync(game);
        }

        public async Task<Game> UpdateAsync(Game game)
        {
            return await _gameRepository.UpdateAsync(game);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _gameRepository.DeleteAsync(id);
        }

        public async Task<(bool IsSuccess, Game Game, string ErrorMessage)> CreateGameAsync(object request)
        {
            var createRequest = request as CreateGameRequest;
            if (createRequest == null)
                throw new ArgumentException("Invalid request type", nameof(request));
                
            var resultValidate = new CreateGameRequestValidator().Validate(createRequest);
            
            if (!resultValidate.IsValid)
            {
                var messages = string.Concat("Message is invalid, validation errors: ", resultValidate.Errors.ConvertToString());
                return (false, null!, messages);
            }

            var game = _mapper.Map<Game>(createRequest);
            var createdGame = await _gameRepository.AddAsync(game);
            return (true, createdGame, string.Empty);
        }

        public async Task<(bool IsSuccess, Game Game, string ErrorMessage)> UpdateGameAsync(object request)
        {
            var updateRequest = request as UpdateGameRequest;
            if (updateRequest == null)
                throw new ArgumentException("Invalid request type", nameof(request));
                
            var resultValidate = new UpdateGameRequestValidator().Validate(updateRequest);
            
            if (!resultValidate.IsValid)
            {
                var messages = string.Concat("Message is invalid, validation errors: ", resultValidate.Errors.ConvertToString());
                return (false, null!, messages);
            }

            var existingGame = await _gameRepository.GetByIdAsync(updateRequest.Id);
            if (existingGame == null)
            {
                return (false, null!, $"Game with ID {updateRequest.Id} not found.");
            }

            _mapper.Map(request, existingGame);
            var updatedGame = await _gameRepository.UpdateAsync(existingGame);
            return (true, updatedGame, null);
        }
    }
}
