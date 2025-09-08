using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Games.Application.Mappings;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class AutoMapperExtensions
    {
        public static IServiceCollection AddAutoMapperConfiguration(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(GameProfile));
            
            return services;
        }
    }
}
