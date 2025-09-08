using Shared.Contracts.Responses;
using System;

namespace Users.Application.DTOs
{
    public class UserResponse : BaseResponse
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string NickName { get; set; }
        public DateTime Birthdate { get; set; }
        public bool EmailConfirmed { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public bool LockoutEnabled { get; set; }
        public AddressDto Address { get; set; }
        public ContactDto Contact { get; set; }
    }

    public class AddressDto
    {
        public string Street { get; set; }
        public int Number { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Complement { get; set; }
    }

    public class ContactDto
    {
        public string Type { get; set; }
        public string Description { get; set; }
    }
}
