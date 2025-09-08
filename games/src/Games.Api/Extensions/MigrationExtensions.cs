using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Games.Infrastructure;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class MigrationExtensions
    {
        public static void ExecuteMigrations(this WebApplication app)
        {
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();
                    
                    // Ensure database is created
                    if (!db.Database.GetService<IRelationalDatabaseCreator>().Exists())
                    {
                        db.Database.EnsureCreated();
                    }
                    else
                    {
                        // Ignore pending model changes for now
                        db.Database.EnsureCreated();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during migration: {ex.Message}");
            }
        }
    }
}
