using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Users.Api.Monitoring
{
    /// <summary>
    /// Extensões para o Prometheus
    /// </summary>
    public static class PrometheusExtension
    {
        /// <summary>
        /// Adiciona os serviços do Prometheus na aplicação
        /// </summary>
        /// <param name="services">A coleção de serviços</param>
        /// <returns>A coleção de serviços com os serviços do Prometheus configurados</returns>
        public static IServiceCollection AddPrometheusServices(this IServiceCollection services)
        {
            // Aqui você pode adicionar o cliente Prometheus, 
            // no monolito possivelmente usa uma biblioteca específica
            // Neste exemplo vamos apenas registrar o collector que criamos

            services.AddMetrics(); // Nosso coletor de métricas
            return services;
        }

        /// <summary>
        /// Configura os middleware do Prometheus na aplicação
        /// </summary>
        /// <param name="app">O construtor de aplicativo</param>
        /// <returns>A aplicação com os middleware do Prometheus configurados</returns>
        public static IApplicationBuilder UsePrometheusMiddleware(this IApplicationBuilder app)
        {
            // Adiciona middleware para coletar métricas HTTP
            app.UseMetricsMiddleware();

            // No monolito possivelmente há um endpoint para expor as métricas para o Prometheus
            // Aqui vamos adicionar um endpoint simples "/metrics" para expor as métricas

            app.Map("/metrics", builder =>
            {
                builder.Run(async context =>
                {
                    var metricsCollector = context.RequestServices.GetRequiredService<MetricsCollector>();
                    var metrics = GetMetricsOutput(metricsCollector);
                    await context.Response.WriteAsync(metrics);
                });
            });

            // Middleware para coletar exceções como métricas
            app.UseExceptionHandler(ConfigureExceptionHandler);

            return app;
        }

        /// <summary>
        /// Configura middleware para contabilizar exceções como métricas
        /// </summary>
        /// <param name="app">O construtor de aplicativo para o middleware de exceção</param>
        private static void ConfigureExceptionHandler(IApplicationBuilder app)
        {
            app.Run(async context =>
            {
                var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                var exception = exceptionHandlerPathFeature?.Error;
                
                if (exception != null)
                {
                    var metricsCollector = context.RequestServices.GetRequiredService<MetricsCollector>();
                    var endpoint = exceptionHandlerPathFeature?.Path ?? "unknown";
                    
                    // Registra a exceção como uma métrica
                    metricsCollector.RecordError(endpoint, exception.GetType().Name);
                    
                    // Middleware para capturar exceções não tratadas
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";
                    
                    await context.Response.WriteAsync($"{{\"error\": \"An unexpected error occurred: {exception.Message}\"}}");
                    
                    // Re-lança a exceção para ser tratada pelo middleware de erro
                    // Em produção, você pode querer apenas logar a exceção
                    // e não relançá-la para evitar expor detalhes internos
                }
                else
                {
                    // Se não houver exceção, apenas retorna um erro genérico
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsync("An unexpected error occurred");
                }
            });
        }

        private static string GetMetricsOutput(MetricsCollector metricsCollector)
        {
            // Gera um output simples das métricas para exemplo
            var successMetrics = metricsCollector.GetSuccessMetrics();
            var errorMetrics = metricsCollector.GetErrorMetrics();
            var responseTimeMetrics = metricsCollector.GetResponseTimeMetrics();
            var responseSizeMetrics = metricsCollector.GetResponseSizeMetrics();
            var httpStatusMetrics = metricsCollector.GetHttpStatusMetrics();

            return $@"
# HELP api_requests_success Successful API requests
# TYPE api_requests_success counter
{FormatSuccessMetrics(successMetrics)}

# HELP api_requests_errors API request errors
# TYPE api_requests_errors counter
{FormatErrorMetrics(errorMetrics)}

# HELP api_response_time_seconds API response time in seconds
# TYPE api_response_time_seconds histogram
{FormatResponseTimeMetrics(responseTimeMetrics)}

# HELP api_response_size_bytes API response size in bytes
# TYPE api_response_size_bytes histogram
{FormatResponseSizeMetrics(responseSizeMetrics)}

# HELP api_http_status HTTP status codes
# TYPE api_http_status counter
{FormatHttpStatusMetrics(httpStatusMetrics)}
";
        }

        private static string FormatSuccessMetrics(IReadOnlyDictionary<string, int> metrics)
        {
            var result = "";
            foreach (var (endpoint, count) in metrics)
            {
                result += $"api_requests_success{{endpoint=\"{endpoint}\"}} {count}\n";
            }
            return result;
        }

        private static string FormatErrorMetrics(IReadOnlyDictionary<string, Dictionary<string, int>> metrics)
        {
            var result = "";
            foreach (var (endpoint, errors) in metrics)
            {
                foreach (var (errorType, count) in errors)
                {
                    result += $"api_requests_errors{{endpoint=\"{endpoint}\",error=\"{errorType}\"}} {count}\n";
                }
            }
            return result;
        }

        private static string FormatResponseTimeMetrics(IReadOnlyDictionary<string, List<double>> metrics)
        {
            var result = "";
            foreach (var (endpoint, times) in metrics)
            {
                foreach (var time in times)
                {
                    result += $"api_response_time_seconds{{endpoint=\"{endpoint}\"}} {time}\n";
                }
            }
            return result;
        }

        private static string FormatResponseSizeMetrics(IReadOnlyDictionary<string, List<long>> metrics)
        {
            var result = "";
            foreach (var (endpoint, sizes) in metrics)
            {
                foreach (var size in sizes)
                {
                    result += $"api_response_size_bytes{{endpoint=\"{endpoint}\"}} {size}\n";
                }
            }
            return result;
        }

        private static string FormatHttpStatusMetrics(IReadOnlyDictionary<string, Dictionary<string, Dictionary<int, int>>> metrics)
        {
            var result = "";
            foreach (var (endpoint, methods) in metrics)
            {
                foreach (var (method, statuses) in methods)
                {
                    foreach (var (status, count) in statuses)
                    {
                        result += $"api_http_status{{endpoint=\"{endpoint}\",method=\"{method}\",status=\"{status}\"}} {count}\n";
                    }
                }
            }
            return result;
        }
    }
}
