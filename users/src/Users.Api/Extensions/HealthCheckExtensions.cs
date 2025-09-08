using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using Users.Infrastructure;
using Prometheus;

namespace Users.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddHealthChecksConfiguration(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddDbContextCheck<UserDbContext>("database", HealthStatus.Unhealthy)
                .AddCheck("self", () => HealthCheckResult.Healthy())
                .ForwardToPrometheus(); // Adiciona integração com Prometheus
            
            return services;
        }
        
        public static IEndpointRouteBuilder MapHealthChecks(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/health", () => Results.Ok(new { status = "ok", service = "Users" }));
            
            endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });
            
            endpoints.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => _.Name.Contains("self")
            });
            
            return endpoints;
        }
    }
}
