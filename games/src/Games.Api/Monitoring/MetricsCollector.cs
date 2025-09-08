using System;
using System.Collections.Generic;

namespace Games.Api.Monitoring
{
    /// <summary>
    /// Coletor de métricas para a aplicação
    /// </summary>
    public class MetricsCollector
    {
        // Métricas de requisições bem-sucedidas por endpoint
        private readonly Dictionary<string, int> _successMetrics = new();

        // Métricas de erros por endpoint e tipo
        private readonly Dictionary<string, Dictionary<string, int>> _errorMetrics = new();

        // Métricas de tempo de resposta (em segundos) por endpoint
        private readonly Dictionary<string, List<double>> _responseTimeMetrics = new();

        // Métricas de tamanho de resposta (em bytes) por endpoint
        private readonly Dictionary<string, List<long>> _responseSizeMetrics = new();

        // Métricas de status HTTP por endpoint e método
        private readonly Dictionary<string, Dictionary<string, Dictionary<int, int>>> _httpStatusMetrics = new();

        /// <summary>
        /// Registra uma requisição bem-sucedida
        /// </summary>
        /// <param name="endpoint">O endpoint da requisição</param>
        public void RecordSuccess(string endpoint)
        {
            if (!_successMetrics.ContainsKey(endpoint))
            {
                _successMetrics[endpoint] = 0;
            }

            _successMetrics[endpoint]++;
        }

        /// <summary>
        /// Registra um erro
        /// </summary>
        /// <param name="endpoint">O endpoint da requisição</param>
        /// <param name="errorType">O tipo de erro</param>
        public void RecordError(string endpoint, string errorType)
        {
            if (!_errorMetrics.ContainsKey(endpoint))
            {
                _errorMetrics[endpoint] = new Dictionary<string, int>();
            }

            if (!_errorMetrics[endpoint].ContainsKey(errorType))
            {
                _errorMetrics[endpoint][errorType] = 0;
            }

            _errorMetrics[endpoint][errorType]++;
        }

        /// <summary>
        /// Registra o tempo de resposta
        /// </summary>
        /// <param name="endpoint">O endpoint da requisição</param>
        /// <param name="responseTimeSeconds">O tempo de resposta em segundos</param>
        public void RecordResponseTime(string endpoint, double responseTimeSeconds)
        {
            if (!_responseTimeMetrics.ContainsKey(endpoint))
            {
                _responseTimeMetrics[endpoint] = new List<double>();
            }

            _responseTimeMetrics[endpoint].Add(responseTimeSeconds);
        }

        /// <summary>
        /// Registra o tamanho da resposta
        /// </summary>
        /// <param name="endpoint">O endpoint da requisição</param>
        /// <param name="responseSizeBytes">O tamanho da resposta em bytes</param>
        public void RecordResponseSize(string endpoint, long responseSizeBytes)
        {
            if (!_responseSizeMetrics.ContainsKey(endpoint))
            {
                _responseSizeMetrics[endpoint] = new List<long>();
            }

            _responseSizeMetrics[endpoint].Add(responseSizeBytes);
        }

        /// <summary>
        /// Registra um código de status HTTP
        /// </summary>
        /// <param name="endpoint">O endpoint da requisição</param>
        /// <param name="method">O método HTTP</param>
        /// <param name="statusCode">O código de status HTTP</param>
        public void RecordHttpStatus(string endpoint, string method, int statusCode)
        {
            if (!_httpStatusMetrics.ContainsKey(endpoint))
            {
                _httpStatusMetrics[endpoint] = new Dictionary<string, Dictionary<int, int>>();
            }

            if (!_httpStatusMetrics[endpoint].ContainsKey(method))
            {
                _httpStatusMetrics[endpoint][method] = new Dictionary<int, int>();
            }

            if (!_httpStatusMetrics[endpoint][method].ContainsKey(statusCode))
            {
                _httpStatusMetrics[endpoint][method][statusCode] = 0;
            }

            _httpStatusMetrics[endpoint][method][statusCode]++;
        }

        /// <summary>
        /// Obtém as métricas de requisições bem-sucedidas
        /// </summary>
        /// <returns>As métricas de requisições bem-sucedidas</returns>
        public IReadOnlyDictionary<string, int> GetSuccessMetrics() => _successMetrics;

        /// <summary>
        /// Obtém as métricas de erros
        /// </summary>
        /// <returns>As métricas de erros</returns>
        public IReadOnlyDictionary<string, Dictionary<string, int>> GetErrorMetrics() => _errorMetrics;

        /// <summary>
        /// Obtém as métricas de tempo de resposta
        /// </summary>
        /// <returns>As métricas de tempo de resposta</returns>
        public IReadOnlyDictionary<string, List<double>> GetResponseTimeMetrics() => _responseTimeMetrics;

        /// <summary>
        /// Obtém as métricas de tamanho de resposta
        /// </summary>
        /// <returns>As métricas de tamanho de resposta</returns>
        public IReadOnlyDictionary<string, List<long>> GetResponseSizeMetrics() => _responseSizeMetrics;

        /// <summary>
        /// Obtém as métricas de status HTTP
        /// </summary>
        /// <returns>As métricas de status HTTP</returns>
        public IReadOnlyDictionary<string, Dictionary<string, Dictionary<int, int>>> GetHttpStatusMetrics() => _httpStatusMetrics;
    }
}
