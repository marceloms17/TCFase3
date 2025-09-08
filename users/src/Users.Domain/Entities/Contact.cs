using System;
using Users.Domain.Enums;

namespace Users.Domain.Entities
{
    public class Contact
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public ContactType ContactType { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public User User { get; set; }
    }
}
