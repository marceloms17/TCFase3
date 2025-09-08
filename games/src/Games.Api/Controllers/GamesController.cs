using AutoMapper;
using Games.Application.DTOs;
using Games.Domain.Entities;
using Games.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Games.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;
        private readonly IMapper _mapper;

        public GamesController(IGameService gameService, IMapper mapper)
        {
            _gameService = gameService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Usuario")]
        public async Task<ActionResult<IEnumerable<GameResponse>>> GetAll()
        {
            var games = await _gameService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<GameResponse>>(games));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Usuario")]
        public async Task<ActionResult<GameResponse>> GetById(Guid id)
        {
            var game = await _gameService.GetByIdAsync(id);
            
            if (game == null)
            {
                return NotFound();
            }
            
            return Ok(_mapper.Map<GameResponse>(game));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<GameResponse>> Create(CreateGameRequest request)
        {
            var result = await _gameService.CreateGameAsync(request);
            
            if (!result.IsSuccess)
            {
                return BadRequest(result.ErrorMessage);
            }
            
            var response = _mapper.Map<GameResponse>(result.Game);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, UpdateGameRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("ID in the URL does not match ID in the request body");
            }
            
            var result = await _gameService.UpdateGameAsync(request);
            
            if (!result.IsSuccess)
            {
                if (result.ErrorMessage.Contains("not found"))
                {
                    return NotFound(result.ErrorMessage);
                }
                
                return BadRequest(result.ErrorMessage);
            }
            
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _gameService.DeleteAsync(id);
            
            if (!result)
            {
                return NotFound();
            }
            
            return NoContent();
        }
    }
}
