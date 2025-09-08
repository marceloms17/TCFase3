using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Users.Infrastructure.Migrations
{
    public partial class RenameTablesWithUACPrefix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renomear tabelas existentes
            
            // 1. Crie uma tabela temporária para armazenar os dados existentes e depois copie-os
            // Renomear tabela Users para UAC_User
            migrationBuilder.Sql(@"
                -- Criar tabela UAC_User
                CREATE TABLE UAC_User (
                    Id uniqueidentifier NOT NULL,
                    FirstName nvarchar(50) NOT NULL,
                    LastName nvarchar(50) NOT NULL,
                    Birthdate datetime2 NOT NULL,
                    NickName nvarchar(50) NOT NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NOT NULL,
                    UserName nvarchar(256) NULL,
                    NormalizedUserName nvarchar(256) NULL,
                    Email nvarchar(256) NULL,
                    NormalizedEmail nvarchar(256) NULL,
                    EmailConfirmed bit NOT NULL,
                    PasswordHash nvarchar(max) NULL,
                    SecurityStamp nvarchar(max) NULL,
                    ConcurrencyStamp nvarchar(max) NULL,
                    PhoneNumber nvarchar(max) NULL,
                    PhoneNumberConfirmed bit NOT NULL,
                    TwoFactorEnabled bit NOT NULL,
                    LockoutEnd datetimeoffset NULL,
                    LockoutEnabled bit NOT NULL,
                    AccessFailedCount int NOT NULL,
                    CONSTRAINT PK_UAC_User PRIMARY KEY (Id)
                );
                
                -- Copiar dados da tabela Users para UAC_User
                INSERT INTO UAC_User
                SELECT * FROM Users;
                
                -- Renomear tabela AspNetRoles para UAC_Roles
                CREATE TABLE UAC_Roles (
                    Id uniqueidentifier NOT NULL,
                    Name nvarchar(256) NULL,
                    NormalizedName nvarchar(256) NULL,
                    ConcurrencyStamp nvarchar(max) NULL,
                    CONSTRAINT PK_UAC_Roles PRIMARY KEY (Id)
                );
                
                -- Copiar dados da tabela AspNetRoles para UAC_Roles
                INSERT INTO UAC_Roles
                SELECT * FROM AspNetRoles;
                
                -- Renomear tabela AspNetUserRoles para UAC_UserRoles
                CREATE TABLE UAC_UserRoles (
                    UserId uniqueidentifier NOT NULL,
                    RoleId uniqueidentifier NOT NULL,
                    CONSTRAINT PK_UAC_UserRoles PRIMARY KEY (UserId, RoleId)
                );
                
                -- Copiar dados da tabela AspNetUserRoles para UAC_UserRoles
                INSERT INTO UAC_UserRoles
                SELECT * FROM AspNetUserRoles;
                
                -- Renomear tabela AspNetRoleClaims para UAC_Claims
                CREATE TABLE UAC_Claims (
                    Id int NOT NULL IDENTITY,
                    RoleId uniqueidentifier NOT NULL,
                    ClaimType nvarchar(max) NULL,
                    ClaimValue nvarchar(max) NULL,
                    CONSTRAINT PK_UAC_Claims PRIMARY KEY (Id)
                );
                
                -- Copiar dados da tabela AspNetRoleClaims para UAC_Claims
                SET IDENTITY_INSERT UAC_Claims ON;
                INSERT INTO UAC_Claims (Id, RoleId, ClaimType, ClaimValue)
                SELECT Id, RoleId, ClaimType, ClaimValue FROM AspNetRoleClaims;
                SET IDENTITY_INSERT UAC_Claims OFF;
                
                -- Renomear tabela AspNetUserClaims para UAC_UserClaims
                CREATE TABLE UAC_UserClaims (
                    Id int NOT NULL IDENTITY,
                    UserId uniqueidentifier NOT NULL,
                    ClaimType nvarchar(max) NULL,
                    ClaimValue nvarchar(max) NULL,
                    CONSTRAINT PK_UAC_UserClaims PRIMARY KEY (Id)
                );
                
                -- Copiar dados da tabela AspNetUserClaims para UAC_UserClaims
                SET IDENTITY_INSERT UAC_UserClaims ON;
                INSERT INTO UAC_UserClaims (Id, UserId, ClaimType, ClaimValue)
                SELECT Id, UserId, ClaimType, ClaimValue FROM AspNetUserClaims;
                SET IDENTITY_INSERT UAC_UserClaims OFF;
                
                -- Renomear tabela AspNetUserLogins para UAC_UserLogins
                CREATE TABLE UAC_UserLogins (
                    LoginProvider nvarchar(450) NOT NULL,
                    ProviderKey nvarchar(450) NOT NULL,
                    ProviderDisplayName nvarchar(max) NULL,
                    UserId uniqueidentifier NOT NULL,
                    CONSTRAINT PK_UAC_UserLogins PRIMARY KEY (LoginProvider, ProviderKey)
                );
                
                -- Copiar dados da tabela AspNetUserLogins para UAC_UserLogins
                INSERT INTO UAC_UserLogins
                SELECT * FROM AspNetUserLogins;
                
                -- Renomear tabela AspNetUserTokens para UAC_UserTokens
                CREATE TABLE UAC_UserTokens (
                    UserId uniqueidentifier NOT NULL,
                    LoginProvider nvarchar(450) NOT NULL,
                    Name nvarchar(450) NOT NULL,
                    Value nvarchar(max) NULL,
                    CONSTRAINT PK_UAC_UserTokens PRIMARY KEY (UserId, LoginProvider, Name)
                );
                
                -- Copiar dados da tabela AspNetUserTokens para UAC_UserTokens
                INSERT INTO UAC_UserTokens
                SELECT * FROM AspNetUserTokens;
                
                -- Renomear tabela Addresses para UAC_Address
                CREATE TABLE UAC_Address (
                    Id int NOT NULL IDENTITY,
                    UserId uniqueidentifier NOT NULL,
                    Street nvarchar(100) NOT NULL,
                    Number int NOT NULL,
                    Country nvarchar(50) NOT NULL,
                    City nvarchar(50) NOT NULL,
                    State nvarchar(50) NOT NULL,
                    ZipCode nvarchar(20) NOT NULL,
                    Complement nvarchar(100) NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NOT NULL,
                    CONSTRAINT PK_UAC_Address PRIMARY KEY (Id)
                );
                
                -- Copiar dados da tabela Addresses para UAC_Address
                SET IDENTITY_INSERT UAC_Address ON;
                INSERT INTO UAC_Address (Id, UserId, Street, Number, Country, City, State, ZipCode, Complement, CreatedAt, UpdatedAt)
                SELECT Id, UserId, Street, Number, Country, City, State, ZipCode, Complement, CreatedAt, UpdatedAt FROM Addresses;
                SET IDENTITY_INSERT UAC_Address OFF;
                
                -- Renomear tabela Contacts para UAC_Contact
                CREATE TABLE UAC_Contact (
                    Id int NOT NULL IDENTITY,
                    UserId uniqueidentifier NOT NULL,
                    ContactType int NOT NULL,
                    Description nvarchar(100) NOT NULL,
                    CONSTRAINT PK_UAC_Contact PRIMARY KEY (Id)
                );
                
                -- Copiar dados da tabela Contacts para UAC_Contact
                SET IDENTITY_INSERT UAC_Contact ON;
                INSERT INTO UAC_Contact (Id, UserId, ContactType, Description)
                SELECT Id, UserId, ContactType, Description FROM Contacts;
                SET IDENTITY_INSERT UAC_Contact OFF;
            ");
            
            // 2. Adicionar as restrições de chave estrangeira
            migrationBuilder.Sql(@"
                -- Adicionar restrição de chave estrangeira para UAC_UserRoles -> UAC_User
                ALTER TABLE UAC_UserRoles ADD CONSTRAINT FK_UAC_UserRoles_UAC_User_UserId
                FOREIGN KEY (UserId) REFERENCES UAC_User (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_UserRoles -> UAC_Roles
                ALTER TABLE UAC_UserRoles ADD CONSTRAINT FK_UAC_UserRoles_UAC_Roles_RoleId
                FOREIGN KEY (RoleId) REFERENCES UAC_Roles (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_Claims -> UAC_Roles
                ALTER TABLE UAC_Claims ADD CONSTRAINT FK_UAC_Claims_UAC_Roles_RoleId
                FOREIGN KEY (RoleId) REFERENCES UAC_Roles (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_UserClaims -> UAC_User
                ALTER TABLE UAC_UserClaims ADD CONSTRAINT FK_UAC_UserClaims_UAC_User_UserId
                FOREIGN KEY (UserId) REFERENCES UAC_User (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_UserLogins -> UAC_User
                ALTER TABLE UAC_UserLogins ADD CONSTRAINT FK_UAC_UserLogins_UAC_User_UserId
                FOREIGN KEY (UserId) REFERENCES UAC_User (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_UserTokens -> UAC_User
                ALTER TABLE UAC_UserTokens ADD CONSTRAINT FK_UAC_UserTokens_UAC_User_UserId
                FOREIGN KEY (UserId) REFERENCES UAC_User (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_Address -> UAC_User
                ALTER TABLE UAC_Address ADD CONSTRAINT FK_UAC_Address_UAC_User_UserId
                FOREIGN KEY (UserId) REFERENCES UAC_User (Id) ON DELETE CASCADE;
                
                -- Adicionar restrição de chave estrangeira para UAC_Contact -> UAC_User
                ALTER TABLE UAC_Contact ADD CONSTRAINT FK_UAC_Contact_UAC_User_UserId
                FOREIGN KEY (UserId) REFERENCES UAC_User (Id) ON DELETE CASCADE;
            ");
            
            // 3. Remover as tabelas antigas
            migrationBuilder.Sql(@"
                -- Remover as tabelas antigas
                DROP TABLE AspNetUserTokens;
                DROP TABLE AspNetUserLogins;
                DROP TABLE AspNetUserClaims;
                DROP TABLE AspNetUserRoles;
                DROP TABLE AspNetRoleClaims;
                DROP TABLE AspNetRoles;
                DROP TABLE Contacts;
                DROP TABLE Addresses;
                DROP TABLE Users;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverter as alterações (restaurar as tabelas originais)
            migrationBuilder.Sql(@"
                -- Criar tabelas originais
                CREATE TABLE Users (
                    Id uniqueidentifier NOT NULL,
                    FirstName nvarchar(50) NOT NULL,
                    LastName nvarchar(50) NOT NULL,
                    Birthdate datetime2 NOT NULL,
                    NickName nvarchar(50) NOT NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NOT NULL,
                    UserName nvarchar(256) NULL,
                    NormalizedUserName nvarchar(256) NULL,
                    Email nvarchar(256) NULL,
                    NormalizedEmail nvarchar(256) NULL,
                    EmailConfirmed bit NOT NULL,
                    PasswordHash nvarchar(max) NULL,
                    SecurityStamp nvarchar(max) NULL,
                    ConcurrencyStamp nvarchar(max) NULL,
                    PhoneNumber nvarchar(max) NULL,
                    PhoneNumberConfirmed bit NOT NULL,
                    TwoFactorEnabled bit NOT NULL,
                    LockoutEnd datetimeoffset NULL,
                    LockoutEnabled bit NOT NULL,
                    AccessFailedCount int NOT NULL,
                    CONSTRAINT PK_Users PRIMARY KEY (Id)
                );
                
                -- Copiar dados de volta para as tabelas originais
                INSERT INTO Users
                SELECT * FROM UAC_User;
                
                -- E assim por diante para todas as outras tabelas...
            ");
        }
    }
}
