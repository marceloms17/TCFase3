using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Users.Infrastructure.Migrations
{
    public partial class SeedAdminUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed do usuário Admin
            migrationBuilder.Sql(@"
                -- Usuário Admin (email: admin@fiap.com, senha: Fiap2025@)
                INSERT INTO UAC_User (Id, FirstName, LastName, Birthdate, NickName, CreatedAt, UpdatedAt, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, PhoneNumber, PhoneNumberConfirmed) 
                VALUES ('991986d7-6621-4645-b3f3-1f3a7e444e13', 'Administrator', 'Fiap', '2000-01-01', 'Admin', GETUTCDATE(), GETUTCDATE(), 'admin@fiap.com', 'ADMIN@FIAP.COM', 'admin@fiap.com', 'ADMIN@FIAP.COM', 1, 'AQAAAAIAAYagAAAAEDIRkvTV/t16Db74P8MsJxvC0XHtFSHKQ4Pjc/513Y7EMIM7+iijS0MYwnopxAjBvw==', 'DOISCTYC74I3SI72F65FCDYEXGOGPHPZ', '04fbbb10-453d-452e-9bf8-58eb9dff5c89', 0, NULL, 1, 0, NULL, 0)
                
                -- Certifique-se de que a role Admin existe
                IF NOT EXISTS (SELECT * FROM UAC_Roles WHERE Id = '8947bbc5-010c-4df8-93f3-35c42cddca40')
                BEGIN
                    INSERT INTO UAC_Roles (Id, Name, NormalizedName, ConcurrencyStamp)
                    VALUES ('8947bbc5-010c-4df8-93f3-35c42cddca40', 'Admin', 'ADMIN', '724786ea-4985-4d67-9beb-67b9790260ef')
                END
                
                -- Associe o usuário Admin à role Admin
                INSERT INTO UAC_UserRoles (UserId, RoleId)
                VALUES ('991986d7-6621-4645-b3f3-1f3a7e444e13', '8947bbc5-010c-4df8-93f3-35c42cddca40')
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM UAC_UserRoles WHERE UserId = '991986d7-6621-4645-b3f3-1f3a7e444e13';
                DELETE FROM UAC_User WHERE Id = '991986d7-6621-4645-b3f3-1f3a7e444e13';
            ");
        }
    }
}
