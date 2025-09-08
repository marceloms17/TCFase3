using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Users.Api.Monitoring
{
    /// <summary>
    /// Extensões para configuração do middleware de métricas
    /// </summary>
    public static class MetricsMiddlewareExtension
    {
        /// <summary>
        /// Adiciona o serviço de métricas
        /// </summary>
        /// <param name="services">A coleção de serviços</param>
        /// <returns>A coleção de serviços com o serviço de métricas configurado</returns>
        public static IServiceCollection AddMetrics(this IServiceCollection services)
        {
            services.AddSingleton<MetricsCollector>();
            return services;
        }

        /// <summary>
        /// Usa o middleware de métricas
        /// </summary>
        /// <param name="app">O construtor de aplicativo</param>
        /// <returns>A aplicação com o middleware de métricas configurado</returns>
        public static IApplicationBuilder UseMetricsMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<MetricsMiddleware>();
            return app;
        }
    }
}
