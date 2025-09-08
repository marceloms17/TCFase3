using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using Games.Infrastructure;
using Prometheus;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddHealthChecksConfiguration(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddDbContextCheck<GameDbContext>("database", HealthStatus.Unhealthy)
                .AddCheck("self", () => HealthCheckResult.Healthy())
                .ForwardToPrometheus(); // Adiciona integração com Prometheus
            
            return services;
        }
        
        public static IEndpointRouteBuilder MapHealthChecks(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/health", () => Results.Ok(new { status = "ok", service = "Games" }));
            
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
