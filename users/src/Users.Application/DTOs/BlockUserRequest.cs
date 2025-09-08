using System;

namespace Users.Application.DTOs
{
    public class BlockUserRequest
    {
        public Guid Id { get; set; }
        public bool EnableBlocking { get; set; }
    }
}
