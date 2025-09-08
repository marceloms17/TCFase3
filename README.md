# Projeto FIAPTC (Microserviços)

Este projeto contém os microsserviços da aplicação FIAPTC, divididos em:

- **Users API**: Gerenciamento de usuários e autenticação
- **Games API**: Gerenciamento de jogos

## Estrutura do Projeto

```
fiaptc/
├── games/             # Microsserviço de Jogos
│   ├── src/           # Código fonte
│   └── tests/         # Testes unitários
├── users/             # Microsserviço de Usuários
│   ├── src/           # Código fonte
│   └── tests/         # Testes unitários
├── monitoring/        # Configurações de monitoramento
│   ├── prometheus/    # Configuração do Prometheus
│   └── grafana/       # Configuração do Grafana
└── docker-compose.yml # Orquestração dos serviços
```

## Iniciando o Projeto

Para iniciar todos os serviços localmente:

```bash
docker-compose up -d
```

## Endpoints das APIs

### Users API
- **URL Base**: http://localhost:5001/api
- **Endpoints**:
  - `POST /auth/login`: Autenticação de usuários
  - `POST /auth/register`: Registro de novos usuários
  - `GET /v1/users/GetByEmail`: Buscar usuário por email
  - `GET /v1/users/GetByNickName`: Buscar usuário por nickname
  - `GET /v1/users/GetById`: Buscar usuário por ID
  - `PATCH /v1/admin/User/Block`: Bloquear usuário (somente Admin)
  - `DELETE /v1/admin/User/Delete`: Deletar usuário (somente Admin)

### Games API
- **URL Base**: http://localhost:5002/api
- **Endpoints**:
  - `GET /games`: Listar todos os jogos
  - `GET /games/{id}`: Buscar jogo por ID
  - `POST /games`: Criar novo jogo
  - `PUT /games/{id}`: Atualizar jogo
  - `DELETE /games/{id}`: Deletar jogo

## Monitoramento

- **Prometheus**: http://localhost:9090
- **Grafana**: http://localhost:3000 (usuário: admin, senha: admin)

## Testes

Para executar os testes unitários:

```bash
# Testes do microsserviço de Usuários
dotnet test users/tests/Users.Tests

# Testes do microsserviço de Jogos
dotnet test games/tests/Games.Tests
```
