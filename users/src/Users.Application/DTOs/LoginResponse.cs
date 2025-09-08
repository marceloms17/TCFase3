using System.ComponentModel.DataAnnotations;

namespace Users.Application.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
    }
}
