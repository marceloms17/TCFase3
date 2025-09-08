using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using Users.Domain.Entities;
using Users.Domain.Enums;

namespace Users.Infrastructure
{
    public class UserDbContext : IdentityDbContext<
        User, 
        IdentityRole<Guid>, 
        Guid, 
        IdentityUserClaim<Guid>, 
        IdentityUserRole<Guid>, 
        IdentityUserLogin<Guid>, 
        IdentityRoleClaim<Guid>, 
        IdentityUserToken<Guid>>
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Renomear tabelas do Identity para seguir o padrão UAC_
            builder.Entity<User>().ToTable("UAC_User");
            builder.Entity<IdentityRole<Guid>>().ToTable("UAC_Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UAC_UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UAC_UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UAC_UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("UAC_Claims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UAC_UserTokens");

            // Configuração do User
            builder.Entity<User>(entity =>
            {
                entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.NickName).HasMaxLength(50).IsRequired();
            });

            // Configuração do Address
            builder.Entity<Address>(entity =>
            {
                entity.ToTable("UAC_Address");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Street).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Number).IsRequired();
                entity.Property(e => e.Country).HasMaxLength(50).IsRequired();
                entity.Property(e => e.City).HasMaxLength(50).IsRequired();
                entity.Property(e => e.State).HasMaxLength(50).IsRequired();
                entity.Property(e => e.ZipCode).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Complement).HasMaxLength(100);

                entity.HasOne(d => d.User)
                    .WithOne(p => p.Address)
                    .HasForeignKey<Address>(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração do Contact
            builder.Entity<Contact>(entity =>
            {
                entity.ToTable("UAC_Contact");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ContactType).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(100).IsRequired();

                entity.HasOne(d => d.User)
                    .WithOne(p => p.Contact)
                    .HasForeignKey<Contact>(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed Roles com IDs fixos para permitir referência no seed do usuário admin
            var adminRoleId = new Guid("8947bbc5-010c-4df8-93f3-35c42cddca40");
            var userRoleId = new Guid("4a226e7c-fb05-4919-a5f0-136bf0633fc3");
            
            builder.Entity<IdentityRole<Guid>>().HasData(
                new IdentityRole<Guid>
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new IdentityRole<Guid>
                {
                    Id = userRoleId,
                    Name = "Usuario",
                    NormalizedName = "USUARIO",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }
            );
            
            // Seed do usuário Admin
            var adminId = new Guid("991986d7-6621-4645-b3f3-1f3a7e444e13");
            
            // Usuário Admin
            builder.Entity<User>().HasData(
                new User
                {
                    Id = adminId,
                    FirstName = "Administrator",
                    LastName = "Fiap",
                    NickName = "Admin",
                    Birthdate = new DateTime(2000, 1, 1),
                    UserName = "admin@fiap.com",
                    NormalizedUserName = "ADMIN@FIAP.COM",
                    Email = "admin@fiap.com",
                    NormalizedEmail = "ADMIN@FIAP.COM",
                    EmailConfirmed = true,
                    // Senha: Fiap2025@
                    PasswordHash = "AQAAAAIAAYagAAAAEDIRkvTV/t16Db74P8MsJxvC0XHtFSHKQ4Pjc/513Y7EMIM7+iijS0MYwnopxAjBvw==",
                    SecurityStamp = "DOISCTYC74I3SI72F65FCDYEXGOGPHPZ",
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    LockoutEnabled = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );
            
            // Relacionamento entre usuário Admin e role Admin
            builder.Entity<IdentityUserRole<Guid>>().HasData(
                new IdentityUserRole<Guid>
                {
                    UserId = adminId,
                    RoleId = adminRoleId
                }
            );
        }
    }
}
