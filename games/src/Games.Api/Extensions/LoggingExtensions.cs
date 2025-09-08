using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System.Diagnostics.CodeAnalysis;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class LoggingExtensions
    {
        public static IHostBuilder AddLoggingConfiguration(this IHostBuilder host)
        {
            host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));
            
            return host;
        }
        
        public static IApplicationBuilder UseLoggingConfiguration(this IApplicationBuilder app)
        {
            app.UseSerilogRequestLogging();
            
            return app;
        }
    }
}
