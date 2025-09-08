using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Users.Application.Abstractions;
using Users.Application.DTOs;
using Users.Domain.Services;

namespace Users.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly Users.Domain.Services.IUserService _userService;

        public AuthController(IAuthenticationService authService, Users.Domain.Services.IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            
            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.ErrorMessage });
            }
            
            return Ok(result.Response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserRequest request)
        {
            await _userService.CreateAsync(request);
            return Ok(new { message = "Usuário registrado!" });
        }
    }
}
