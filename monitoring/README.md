# Monitoramento com Prometheus e Grafana para Microsserviços

Este documento descreve a implementação de monitoramento para os microsserviços FIAPTC usando Prometheus e Grafana.

## Visão Geral

A solução de monitoramento implementada permite:

- Coletar métricas de performance das APIs de microsserviços .NET
- Monitorar tempo de resposta, taxa de requisições e erros
- Visualizar dados de performance em dashboards personalizados
- Configurar alertas para condições críticas

## Componentes

### 1. Prometheus

O Prometheus é uma solução de monitoramento de código aberto que coleta e armazena métricas em uma série temporal, permitindo consultas, visualizações e alertas.

**Principais características implementadas:**
- Coleta de métricas das APIs de microsserviços .NET
- Armazenamento de métricas por tempo
- API de consulta para dashboards Grafana

### 2. Grafana

O Grafana é uma plataforma de visualização e análise que permite criar dashboards interativos para métricas coletadas.

**Principais características implementadas:**
- Dashboard para métricas das APIs de microsserviços .NET
- Visualização de requisições HTTP, tempo de resposta e erros
- Monitoramento de recursos (CPU, memória)

### 3. Integração com .NET

As APIs de microsserviços .NET foram instrumentadas para expor métricas para o Prometheus usando os seguintes componentes:

- **prometheus-net**: Biblioteca principal para integração com Prometheus
- **prometheus-net.AspNetCore**: Middleware para coletar métricas HTTP
- **prometheus-net.DotNetRuntime**: Coletor de métricas do runtime .NET
- **MetricsMiddleware**: Middleware personalizado para métricas específicas da aplicação

## Métricas Implementadas

A implementação atual coleta as seguintes métricas:

### Métricas HTTP
- Taxa de requisições
- Tempo de resposta (histograma)
- Contagem de erros por código de status

### Métricas Específicas dos Microsserviços
- Métricas específicas para o microsserviço de Usuários
- Métricas específicas para o microsserviço de Jogos
