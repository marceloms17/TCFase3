using Microsoft.AspNetCore.Builder;
using System.Diagnostics.CodeAnalysis;
using Games.Api.Middleware;
using Prometheus;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseApplicationMiddlewares(this IApplicationBuilder app)
        {
            // Add correlation ID middleware
            app.UseCorrelationId();
            
            // Add role authorization middleware
            app.UseMiddleware<RoleAuthorizationMiddleware>();

            // Add monitoring middleware - using Prometheus package directly
            app.UseMetricServer();
            app.UseHttpMetrics();

            return app;
        }
    }
}
