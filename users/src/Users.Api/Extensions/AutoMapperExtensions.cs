using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Users.Application.Mappings;

namespace Users.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class AutoMapperExtensions
    {
        public static IServiceCollection AddAutoMapperConfiguration(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(UserProfile));
            
            return services;
        }
    }
}
