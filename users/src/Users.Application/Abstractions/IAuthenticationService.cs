using System.Threading.Tasks;
using Users.Application.DTOs;

namespace Users.Application.Abstractions
{
    public interface IAuthenticationService
    {
        Task<(bool IsSuccess, LoginResponse Response, string ErrorMessage)> LoginAsync(LoginRequest request);
    }
}
