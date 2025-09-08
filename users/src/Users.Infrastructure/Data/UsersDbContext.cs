using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Users.Infrastructure.Data
{
    // use os tipos nativos do Identity por enquanto
    public class UsersDbContext
        : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid,
            IdentityUserClaim<Guid>, IdentityUserRole<Guid>, IdentityUserLogin<Guid>,
            IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
    {
        public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options) { }

        // DbSet<Address> etc., se necessário

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // TODO: suas configurações/fluent mappings aqui
        }
    }
}
