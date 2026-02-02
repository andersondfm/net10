# 🚀 Task Management API - Clean Architecture with .NET 10

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=for-the-badge&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)
[![Build Status](https://img.shields.io/github/workflow/status/yourusername/task-management-api/CI?style=for-the-badge)](https://github.com/yourusername/task-management-api/actions)

> **Uma API REST de alta performance construída com Clean Architecture, Domain-Driven Design (DDD), CQRS, e princípios SOLID**

Este projeto demonstra as melhores práticas de desenvolvimento em .NET, criado como referência para arquiteturas corporativas e portfólio profissional.

---

## 📋 Índice

- [Sobre o Projeto](#-sobre-o-projeto)
- [Arquitetura](#️-arquitetura)
- [Tecnologias](#-tecnologias)
- [Padrões de Design](#-padrões-de-design)
- [Início Rápido](#-início-rápido)
- [Endpoints da API](#-endpoints-da-api)
- [Testes](#-testes)
- [Docker](#-docker)
- [CI/CD](#-cicd)
- [Estrutura do Projeto](#-estrutura-do-projeto)
- [Contribuindo](#-contribuindo)
- [Licença](#-licença)

---

## 🎯 Sobre o Projeto

**Task Management API** é uma API REST completa para gerenciamento de projetos e tarefas, desenvolvida seguindo os princípios de **Clean Architecture** e **Domain-Driven Design**.

### ✨ Características Principais

- ✅ **Clean Architecture** - Separação clara de responsabilidades em camadas
- ✅ **Domain-Driven Design (DDD)** - Modelagem rica de domínio com Aggregates, Entities e Value Objects
- ✅ **CQRS Pattern** - Separação entre Commands e Queries com MediatR
- ✅ **SOLID Principles** - Código manutenível e extensível
- ✅ **Repository Pattern** - Abstração do acesso a dados
- ✅ **Unit of Work Pattern** - Gerenciamento de transações
- ✅ **TDD (Test-Driven Development)** - Testes unitários abrangentes
- ✅ **Validação com FluentValidation** - Validações declarativas e robustas
- ✅ **AutoMapper** - Mapeamento objeto-objeto eficiente
- ✅ **Entity Framework Core** - ORM com suporte a múltiplos bancos
- ✅ **Swagger/OpenAPI** - Documentação interativa da API
- ✅ **Serilog** - Logging estruturado
- ✅ **Health Checks** - Monitoramento de saúde da aplicação
- ✅ **Docker & Docker Compose** - Containerização completa
- ✅ **CI/CD com GitHub Actions** - Pipeline automatizado

---

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture**, organizando o código em camadas concêntricas:

```
┌─────────────────────────────────────────┐
│          Presentation Layer             │
│         (TaskManagement.API)            │
│  Controllers, Middleware, DTOs          │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│        Application Layer                │
│    (TaskManagement.Application)         │
│  Use Cases, CQRS, Validators, DTOs      │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│       Infrastructure Layer              │
│   (TaskManagement.Infrastructure)       │
│  EF Core, Repositories, External APIs   │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│          Domain Layer                   │
│      (TaskManagement.Domain)            │
│  Entities, Value Objects, Domain Events │
└─────────────────────────────────────────┘
```

### Camadas

#### 🎨 **Domain Layer** (Centro)
- **Entities**: `Project`, `ProjectTask`, `User`
- **Value Objects**: `Email`, `DateRange`
- **Domain Events**: `ProjectCreatedEvent`, `TaskAddedToProjectEvent`
- **Interfaces**: Contratos de repositórios
- **Enums**: `TaskStatus`, `TaskPriority`

#### 💼 **Application Layer**
- **Commands**: `CreateProjectCommand`, `UpdateTaskStatusCommand`
- **Queries**: `GetAllProjectsQuery`, `GetProjectByIdQuery`
- **Handlers**: Implementações CQRS com MediatR
- **Validators**: FluentValidation para cada comando
- **DTOs**: Objetos de transferência de dados
- **Behaviors**: Pipeline behaviors (validação)

#### 🔧 **Infrastructure Layer**
- **DbContext**: Configuração EF Core
- **Repositories**: Implementações concretas
- **Unit of Work**: Coordenação de transações
- **Migrations**: Controle de versionamento do banco

#### 🌐 **Presentation Layer (API)**
- **Controllers**: Endpoints REST
- **Middleware**: Exception handling, logging
- **Health Checks**: Monitoramento
- **Swagger**: Documentação automática

---

## 🛠️ Tecnologias

### Core
- ![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet) **.NET 10.0** - Framework principal
- ![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=c-sharp) **C# 12** - Linguagem de programação

### Bibliotecas e Frameworks
- **MediatR** `12.2.0` - Implementação CQRS
- **FluentValidation** `11.9.0` - Validações
- **AutoMapper** `13.0.1` - Object mapping
- **Entity Framework Core** `10.0` - ORM
- **Swashbuckle** `7.2.0` - Swagger/OpenAPI
- **Serilog** `8.0.0` - Logging estruturado

### Testes
- **xUnit** `2.9.2` - Framework de testes
- **FluentAssertions** `6.12.0` - Assertions fluentes
- **Moq** `4.20.70` - Mocking
- **Coverlet** `6.0.2` - Code coverage

### DevOps
- **Docker** - Containerização
- **GitHub Actions** - CI/CD
- **Docker Compose** - Orquestração

---

## 🎨 Padrões de Design

### 🧩 SOLID Principles

- **S** - Single Responsibility: Cada classe tem uma única responsabilidade
- **O** - Open/Closed: Aberto para extensão, fechado para modificação
- **L** - Liskov Substitution: Interfaces bem definidas
- **I** - Interface Segregation: Interfaces específicas por contexto
- **D** - Dependency Inversion: Dependências abstratas via DI

### 🎯 DDD (Domain-Driven Design)

- **Aggregates**: `Project` (aggregate root) gerencia `Tasks`
- **Entities**: Objetos com identidade única
- **Value Objects**: `Email`, `DateRange` (imutáveis)
- **Domain Events**: Comunicação entre aggregates
- **Repository Pattern**: Abstração de persistência
- **Ubiquitous Language**: Linguagem compartilhada

### 🔄 CQRS (Command Query Responsibility Segregation)

- **Commands**: Alteram estado (`CreateProjectCommand`)
- **Queries**: Apenas leitura (`GetAllProjectsQuery`)
- **Handlers**: Processam commands/queries
- **Mediator**: MediatR coordena fluxo

### 🧪 TDD (Test-Driven Development)

- Testes unitários para lógica de domínio
- Testes de integração para API endpoints
- Code coverage > 80%

---

## 🚀 Início Rápido

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (preview)
- [Docker](https://www.docker.com/get-started) (opcional)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)

### Instalação

1. **Clone o repositório**
```bash
git clone https://github.com/yourusername/task-management-api.git
cd task-management-api
```

2. **Restaure as dependências**
```bash
dotnet restore TaskManagement.sln
```

3. **Build do projeto**
```bash
dotnet build TaskManagement.sln --configuration Release
```

4. **Execute a API**
```bash
cd src/TaskManagement.API
dotnet run
```

5. **Acesse o Swagger**
```
https://localhost:5001
```

### Usando Docker

1. **Build da imagem**
```bash
docker-compose build
```

2. **Execute os containers**
```bash
docker-compose up
```

3. **Acesse a API**
```
http://localhost:5000
```

---

## 📡 Endpoints da API

### 👤 Users

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `POST` | `/api/users` | Criar novo usuário |

### 📁 Projects

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `GET` | `/api/projects` | Listar todos os projetos |
| `GET` | `/api/projects/{id}` | Obter projeto por ID |
| `POST` | `/api/projects` | Criar novo projeto |
| `PUT` | `/api/projects/{id}` | Atualizar projeto |
| `DELETE` | `/api/projects/{id}` | Deletar projeto |

### ✅ Tasks

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `POST` | `/api/tasks` | Adicionar tarefa ao projeto |
| `PATCH` | `/api/tasks/{id}/status` | Atualizar status da tarefa |

### 🏥 Health

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| `GET` | `/health` | Verificar saúde da API |

### Exemplo de Request

**POST /api/users**
```json
{
  "name": "João Silva",
  "email": "joao.silva@email.com",
  "role": "Developer"
}
```

**POST /api/projects**
```json
{
  "name": "Novo Sistema",
  "description": "Sistema de gerenciamento",
  "startDate": "2026-02-01",
  "endDate": "2026-05-01",
  "ownerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

---

## 🧪 Testes

### Executar Testes Unitários

```bash
dotnet test tests/TaskManagement.UnitTests/TaskManagement.UnitTests.csproj
```

### Executar Testes de Integração

```bash
dotnet test tests/TaskManagement.IntegrationTests/TaskManagement.IntegrationTests.csproj
```

### Executar Todos os Testes com Coverage

```bash
dotnet test TaskManagement.sln --collect:"XPlat Code Coverage"
```

### Estrutura de Testes

- **Domain Tests**: Validação de regras de negócio
  - `ProjectTests.cs` - Testes do aggregate Project
  - `ProjectTaskTests.cs` - Testes da entidade Task
  - `EmailTests.cs` - Testes do Value Object Email
  - `DateRangeTests.cs` - Testes do Value Object DateRange

- **Application Tests**: Testes de handlers CQRS
  - `CreateProjectCommandHandlerTests.cs`

- **Integration Tests**: Testes end-to-end
  - `ProjectsApiTests.cs` - Testes dos endpoints

---

## 🐳 Docker

### Build Manual

```bash
docker build -t taskmanagement-api:latest .
```

### Run

```bash
docker run -p 5000:8080 taskmanagement-api:latest
```

### Docker Compose

```bash
# Subir todos os serviços
docker-compose up -d

# Ver logs
docker-compose logs -f

# Parar serviços
docker-compose down
```

---

## 🔄 CI/CD

O projeto utiliza **GitHub Actions** para CI/CD automático:

### Pipeline

1. **Build & Test** - Compila e executa testes
2. **Code Quality** - Análise de código
3. **Docker Build** - Cria e publica imagem Docker

### Configuração

Os seguintes secrets devem ser configurados no GitHub:

- `DOCKER_USERNAME` - Usuário Docker Hub
- `DOCKER_PASSWORD` - Senha Docker Hub
- `CODECOV_TOKEN` - Token Codecov (opcional)

---

## 📂 Estrutura do Projeto

```
TaskManagement/
├── src/
│   ├── TaskManagement.API/              # Camada de Apresentação
│   │   ├── Controllers/                 # API Controllers
│   │   ├── Middleware/                  # Custom Middleware
│   │   ├── HealthChecks/                # Health Check implementations
│   │   └── Program.cs                   # Entry point
│   │
│   ├── TaskManagement.Application/      # Camada de Aplicação
│   │   ├── Features/                    # CQRS Features
│   │   │   ├── Projects/
│   │   │   │   ├── Commands/            # Commands & Handlers
│   │   │   │   └── Queries/             # Queries & Handlers
│   │   │   ├── Tasks/
│   │   │   └── Users/
│   │   ├── DTOs/                        # Data Transfer Objects
│   │   ├── Mappings/                    # AutoMapper Profiles
│   │   ├── Behaviors/                   # MediatR Behaviors
│   │   └── DependencyInjection.cs
│   │
│   ├── TaskManagement.Domain/           # Camada de Domínio
│   │   ├── Entities/                    # Domain Entities
│   │   ├── ValueObjects/                # Value Objects
│   │   ├── Events/                      # Domain Events
│   │   ├── Enums/                       # Enumerations
│   │   ├── Interfaces/                  # Repository Contracts
│   │   └── Common/                      # Base Classes
│   │
│   └── TaskManagement.Infrastructure/   # Camada de Infraestrutura
│       ├── Persistence/                 # EF Core
│       │   ├── Configurations/          # Entity Configurations
│       │   └── ApplicationDbContext.cs
│       ├── Repositories/                # Repository Implementations
│       ├── UnitOfWork.cs
│       └── DependencyInjection.cs
│
├── tests/
│   ├── TaskManagement.UnitTests/        # Testes Unitários
│   │   ├── Domain/
│   │   └── Application/
│   └── TaskManagement.IntegrationTests/ # Testes de Integração
│
├── .github/
│   └── workflows/
│       └── dotnet-ci.yml                # GitHub Actions CI/CD
│
├── Dockerfile                           # Docker configuration
├── docker-compose.yml                   # Docker Compose
├── .gitignore
├── .dockerignore
├── TaskManagement.sln                   # Solution file
└── README.md
```

---

## 🎓 Conceitos Demonstrados

### Clean Architecture
- ✅ Independência de frameworks
- ✅ Testabilidade
- ✅ Independência de UI
- ✅ Independência de banco de dados
- ✅ Independência de agentes externos

### Domain-Driven Design
- ✅ Ubiquitous Language
- ✅ Bounded Contexts
- ✅ Aggregates e Aggregate Roots
- ✅ Entities com identidade
- ✅ Value Objects imutáveis
- ✅ Domain Events
- ✅ Repository Pattern

### SOLID Principles
- ✅ Single Responsibility
- ✅ Open/Closed
- ✅ Liskov Substitution
- ✅ Interface Segregation
- ✅ Dependency Inversion

### Design Patterns
- ✅ CQRS
- ✅ Mediator
- ✅ Repository
- ✅ Unit of Work
- ✅ Factory
- ✅ Builder
- ✅ Strategy (via validações)

---

## 👨‍💻 Autor

**Seu Nome**

- Engenheiro de Software | Arquiteto de Soluções
- 20+ anos de experiência
- Especialista em .NET, Clean Architecture e DDD

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white)](https://linkedin.com/in/seu-perfil)
[![GitHub](https://img.shields.io/badge/GitHub-100000?style=for-the-badge&logo=github&logoColor=white)](https://github.com/seu-usuario)

---

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

---

## 🤝 Contribuindo

Contribuições são bem-vindas! Para contribuir:

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

---

## 📚 Recursos e Referências

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Domain-Driven Design - Eric Evans](https://www.domainlanguage.com/ddd/)
- [Microsoft .NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

---

## 🌟 Showcase

Este projeto demonstra:

- ✨ Expertise em arquitetura de software corporativo
- ✨ Domínio de padrões e princípios avançados
- ✨ Capacidade de criar código limpo, testável e manutenível
- ✨ Conhecimento em DevOps e containerização
- ✨ Visão de produto e negócios através do código

**Ideal para demonstração em portfólio profissional e entrevistas técnicas.**

---

<div align="center">

**⭐ Se este projeto foi útil, considere dar uma estrela!**

Made with ❤️ and .NET 10

</div>
