using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Games.Infrastructure;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class DbContextExtensions
    {
        public static IServiceCollection AddDbContextConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<GameDbContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("GamesDb")));
                
            return services;
        }
    }
}
