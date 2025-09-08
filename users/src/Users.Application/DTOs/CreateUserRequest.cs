using System;

namespace Users.Application.DTOs
{
    public class CreateUserRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string NickName { get; set; }
        public DateTime Birthdate { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        
        public AddressDto Address { get; set; }
    }
}
