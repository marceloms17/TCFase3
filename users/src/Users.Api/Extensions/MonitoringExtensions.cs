using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Prometheus;
using Users.Api.Monitoring;

namespace Users.Api.Extensions
{
    public static class MonitoringExtensions
    {
        public static IServiceCollection AddMonitoringConfiguration(this IServiceCollection services)
        {
            // Adiciona configuração do Prometheus usando a biblioteca oficial
            services.AddSingleton<MetricsCollector>();
            
            // Adiciona o coletor de métricas do runtime .NET
            Prometheus.DotNetRuntime.DotNetRuntimeStatsBuilder.Default().StartCollecting();
            
            return services;
        }
        
        public static IApplicationBuilder UseMonitoringMiddleware(this IApplicationBuilder app)
        {
            // Usa o middleware de métricas customizado
            app.UseMetricsMiddleware();
            
            // Adiciona endpoint do Prometheus para expor métricas
            app.UseMetricServer();
            
            // Middleware do Prometheus para contabilizar requisições HTTP
            app.UseHttpMetrics();
            
            return app;
        }
    }
}
