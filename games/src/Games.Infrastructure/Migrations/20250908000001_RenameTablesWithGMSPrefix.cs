using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Games.Infrastructure.Migrations
{
    public partial class RenameTablesWithGMSPrefix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renomear tabela Games para GMS_Games
            migrationBuilder.Sql(@"
                -- Criar tabela GMS_Games com a mesma estrutura de Games
                CREATE TABLE GMS_Games (
                    Id uniqueidentifier NOT NULL,
                    Title nvarchar(100) NOT NULL,
                    Description nvarchar(max) NOT NULL,
                    Price decimal(18,2) NOT NULL,
                    Rating decimal(3,1) NOT NULL,
                    Developer nvarchar(100) NOT NULL,
                    IndicatedAgeRating nvarchar(10) NOT NULL,
                    HourPlayed decimal(18,2) NOT NULL,
                    ImageUrl nvarchar(255) NOT NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NULL,
                    CONSTRAINT PK_GMS_Games PRIMARY KEY (Id)
                );

                -- Copiar os dados de Games para GMS_Games
                INSERT INTO GMS_Games (Id, Title, Description, Price, Rating, Developer, IndicatedAgeRating, HourPlayed, ImageUrl, CreatedAt, UpdatedAt)
                SELECT Id, Title, Description, Price, Rating, Developer, IndicatedAgeRating, HourPlayed, ImageUrl, CreatedAt, UpdatedAt
                FROM Games;
            ");

            // Renomear tabela GenreTypes para GMS_GenreTypes
            migrationBuilder.Sql(@"
                -- Criar tabela GMS_GenreTypes com a mesma estrutura de GenreTypes
                CREATE TABLE GMS_GenreTypes (
                    Id int NOT NULL IDENTITY(1,1),
                    Description nvarchar(50) NOT NULL,
                    CONSTRAINT PK_GMS_GenreTypes PRIMARY KEY (Id)
                );

                -- Copiar os dados de GenreTypes para GMS_GenreTypes
                SET IDENTITY_INSERT GMS_GenreTypes ON;
                INSERT INTO GMS_GenreTypes (Id, Description)
                SELECT Id, Description
                FROM GenreTypes;
                SET IDENTITY_INSERT GMS_GenreTypes OFF;
            ");

            // Renomear tabela GameGenres para GMS_GameGenres
            migrationBuilder.Sql(@"
                -- Criar tabela GMS_GameGenres com a mesma estrutura de GameGenres
                CREATE TABLE GMS_GameGenres (
                    IdGame uniqueidentifier NOT NULL,
                    IdGenre int NOT NULL,
                    CONSTRAINT PK_GMS_GameGenres PRIMARY KEY (IdGame, IdGenre)
                );

                -- Copiar os dados de GameGenres para GMS_GameGenres
                INSERT INTO GMS_GameGenres (IdGame, IdGenre)
                SELECT IdGame, IdGenre
                FROM GameGenres;
            ");

            // Adicionar as chaves estrangeiras para GMS_GameGenres
            migrationBuilder.Sql(@"
                -- Adicionar FK para GMS_Games
                ALTER TABLE GMS_GameGenres
                ADD CONSTRAINT FK_GMS_GameGenres_GMS_Games_IdGame
                FOREIGN KEY (IdGame) REFERENCES GMS_Games (Id) ON DELETE CASCADE;

                -- Adicionar FK para GMS_GenreTypes
                ALTER TABLE GMS_GameGenres
                ADD CONSTRAINT FK_GMS_GameGenres_GMS_GenreTypes_IdGenre
                FOREIGN KEY (IdGenre) REFERENCES GMS_GenreTypes (Id) ON DELETE CASCADE;

                -- Adicionar índice para IdGenre
                CREATE INDEX IX_GMS_GameGenres_IdGenre ON GMS_GameGenres (IdGenre);
            ");

            // Remover tabelas antigas após a migração dos dados
            migrationBuilder.Sql(@"
                -- Remover tabela GameGenres e suas chaves estrangeiras
                DROP TABLE GameGenres;

                -- Remover tabela Games
                DROP TABLE Games;

                -- Remover tabela GenreTypes
                DROP TABLE GenreTypes;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recriar as tabelas originais
            migrationBuilder.Sql(@"
                -- Criar tabela Games com a mesma estrutura de GMS_Games
                CREATE TABLE Games (
                    Id uniqueidentifier NOT NULL,
                    Title nvarchar(100) NOT NULL,
                    Description nvarchar(max) NOT NULL,
                    Price decimal(18,2) NOT NULL,
                    Rating decimal(3,1) NOT NULL,
                    Developer nvarchar(100) NOT NULL,
                    IndicatedAgeRating nvarchar(10) NOT NULL,
                    HourPlayed decimal(18,2) NOT NULL,
                    ImageUrl nvarchar(255) NOT NULL,
                    CreatedAt datetime2 NOT NULL,
                    UpdatedAt datetime2 NULL,
                    CONSTRAINT PK_Games PRIMARY KEY (Id)
                );

                -- Criar tabela GenreTypes com a mesma estrutura de GMS_GenreTypes
                CREATE TABLE GenreTypes (
                    Id int NOT NULL IDENTITY(1,1),
                    Description nvarchar(50) NOT NULL,
                    CONSTRAINT PK_GenreTypes PRIMARY KEY (Id)
                );

                -- Criar tabela GameGenres com a mesma estrutura de GMS_GameGenres
                CREATE TABLE GameGenres (
                    IdGame uniqueidentifier NOT NULL,
                    IdGenre int NOT NULL,
                    CONSTRAINT PK_GameGenres PRIMARY KEY (IdGame, IdGenre)
                );
            ");

            // Copiar os dados de volta para as tabelas originais
            migrationBuilder.Sql(@"
                -- Copiar os dados de GMS_Games para Games
                INSERT INTO Games (Id, Title, Description, Price, Rating, Developer, IndicatedAgeRating, HourPlayed, ImageUrl, CreatedAt, UpdatedAt)
                SELECT Id, Title, Description, Price, Rating, Developer, IndicatedAgeRating, HourPlayed, ImageUrl, CreatedAt, UpdatedAt
                FROM GMS_Games;

                -- Copiar os dados de GMS_GenreTypes para GenreTypes
                SET IDENTITY_INSERT GenreTypes ON;
                INSERT INTO GenreTypes (Id, Description)
                SELECT Id, Description
                FROM GMS_GenreTypes;
                SET IDENTITY_INSERT GenreTypes OFF;

                -- Copiar os dados de GMS_GameGenres para GameGenres
                INSERT INTO GameGenres (IdGame, IdGenre)
                SELECT IdGame, IdGenre
                FROM GMS_GameGenres;
            ");

            // Adicionar as chaves estrangeiras para GameGenres
            migrationBuilder.Sql(@"
                -- Adicionar FK para Games
                ALTER TABLE GameGenres
                ADD CONSTRAINT FK_GameGenres_Games_IdGame
                FOREIGN KEY (IdGame) REFERENCES Games (Id) ON DELETE CASCADE;

                -- Adicionar FK para GenreTypes
                ALTER TABLE GameGenres
                ADD CONSTRAINT FK_GameGenres_GenreTypes_IdGenre
                FOREIGN KEY (IdGenre) REFERENCES GenreTypes (Id) ON DELETE CASCADE;

                -- Adicionar índice para IdGenre
                CREATE INDEX IX_GameGenres_IdGenre ON GameGenres (IdGenre);
            ");

            // Remover tabelas com prefixo GMS_ após a migração dos dados
            migrationBuilder.Sql(@"
                -- Remover tabela GMS_GameGenres e suas chaves estrangeiras
                DROP TABLE GMS_GameGenres;

                -- Remover tabela GMS_Games
                DROP TABLE GMS_Games;

                -- Remover tabela GMS_GenreTypes
                DROP TABLE GMS_GenreTypes;
            ");
        }
    }
}
