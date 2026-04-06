# iDez Challenge - Consulta de Municípios

Aplicação fullstack para consulta de municípios brasileiros por UF. Backend em .NET 8 (Clean Architecture, CQRS, MediatR) + Frontend em React + Vite + TypeScript.

---

## Rodando o Projeto Completo

### Via Docker (recomendado)

```bash
docker compose up --build
```

| Serviço | URL |
|---|---|
| Frontend | http://localhost:3000 |
| Backend API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger (apenas dev) |

### Rodando Separadamente

**Backend:**
```bash
cd backend/src/Api
dotnet run
# API em http://localhost:5161
```

**Frontend:**
```bash
cd frontend
npm install
npm run dev
# Frontend em http://localhost:5173
```

---

## Arquitetura

O projeto segue **Clean Architecture** com separação clara de responsabilidades:

```
backend/
├── src/
│   ├── Domain/              # Entidades, DTOs e interfaces de domínio
│   ├── SharedKernel/        # Exceções customizadas compartilhadas
│   ├── Application/         # CQRS (Queries/Handlers), Validators, Behaviors, Interfaces
│   ├── Infrastructure/      # Providers externos (Brasil API, IBGE), Factory
│   └── Api/                 # Controllers, Contracts, Middleware, Conventions
├── tests/
│   ├── UnitTests/           # Testes unitários (28 testes)
│   └── IntegrationTests/    # Testes de integração (7 testes)
├── Dockerfile
└── iDez.sln

frontend/
├── src/
│   ├── components/          # UfInput, MunicipalityList, Loading, ErrorMessage, Pagination
│   ├── pages/               # HomePage
│   ├── services/            # municipalitiesService (fetch API)
│   ├── types/               # Municipality, PaginatedResponse
│   ├── App.tsx
│   └── main.tsx
├── Dockerfile
├── nginx.conf
└── .env
└── iDez.sln
```

**Direção das dependências:**
```
Api → Application → Domain
Api → Infrastructure → Application → Domain
         ↓
    SharedKernel
```

---

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 8 | Framework |
| MediatR | CQRS / Pipeline Behaviors |
| FluentValidation | Validação de requests |
| IMemoryCache | Cache em memória por UF |
| HttpClientFactory | Chamadas HTTP tipadas |
| Swagger / OpenAPI | Documentação interativa |
| xUnit + FluentAssertions + NSubstitute | Testes |
| Docker | Containerização |
| GitHub Actions | CI/CD |

---

## Como Executar

### Local

```bash
cd backend/src/Api
dotnet run
# API disponível em http://localhost:5161
# Swagger em http://localhost:5161/swagger
```

### Docker

```bash
# Build e run
docker build -t idez-api ./backend
docker run -p 8080:8080 -e PROVIDER=BRASIL_API idez-api

# Ou via docker-compose (na raiz do projeto)
docker compose up -d
```

### Variável de Ambiente - Provider

O provider de dados é configurável sem alterar código:

| Valor | API consumida |
|---|---|
| `BRASIL_API` (padrão) | `https://brasilapi.com.br/api/ibge/municipios/v1/{UF}` |
| `IBGE` | `https://servicodados.ibge.gov.br/api/v1/localidades/estados/{UF}/municipios` |

**Formas de configurar:**

```bash
# Via variável de ambiente
PROVIDER=IBGE dotnet run

# Via appsettings.Development.json
{ "Provider": "IBGE" }

# Via Docker
docker run -e PROVIDER=IBGE idez-api
```

Prioridade: `appsettings` → variável de ambiente → default (`BRASIL_API`).

---

## Endpoints

Base URL: `http://localhost:8080` (Docker) ou `http://localhost:5161` (local)

### GET /api/municipalities/{uf}

Lista municípios de uma UF com paginação.

**Parâmetros:**

| Parâmetro | Tipo | Local | Obrigatório | Descrição |
|---|---|---|---|---|
| `uf` | string | path | sim | Código UF (2 letras) |
| `page` | int | query | não | Página (default: 1) |
| `pageSize` | int | query | não | Itens por página (default: 10, max: 100) |

**Exemplo de Request:**
```
GET /api/municipalities/GO?page=1&pageSize=5
```

**Exemplo de Response (200):**
```json
{
  "data": [
    { "name": "ABADIA DE GOIÁS", "ibge_code": "5200050" },
    { "name": "ABADIÂNIA", "ibge_code": "5200100" }
  ],
  "page": 1,
  "pageSize": 5,
  "totalCount": 246,
  "totalPages": 50
}
```

**Respostas de Erro:**

| Status | Cenário | Exemplo |
|---|---|---|
| 400 | UF inválida | `{"status":400,"title":"Validation Error","errors":[...]}` |
| 502 | Falha no provider externo | `{"status":502,"title":"Bad Gateway","detail":"..."}` |
| 504 | Timeout no provider | `{"status":504,"title":"Gateway Timeout","detail":"..."}` |
| 500 | Erro inesperado | `{"status":500,"title":"Internal Server Error","detail":"..."}` |

---

## Padrões e Decisões Técnicas

### CQRS com MediatR
Cada operação é uma Query/Command com Handler dedicado. Novos endpoints seguem o mesmo padrão:

1. Criar `Query` ou `Command` em `Application/Queries/` ou `Application/Commands/`
2. Criar `Handler` correspondente
3. Criar `Validator` (opcional, FluentValidation)
4. O controller apenas despacha via `_mediator.Send()`

### Pipeline Behaviors
Executados automaticamente em toda request MediatR:

1. **LoggingBehavior** — Loga request, response e tempo de execução
2. **ValidationBehavior** — Executa validators antes do handler

Para adicionar um novo behavior: criar classe implementando `IPipelineBehavior<,>` e registrar em `Application/DependencyInjection.cs`.

### Strategy Pattern (Providers)
Novos providers de dados seguem o padrão:

1. Implementar `IMunicipalityProvider` em `Infrastructure/Providers/NovoProvider/`
2. Registrar HttpClient tipado em `Infrastructure/DependencyInjection.cs`
3. Adicionar case no switch de `MunicipalityProviderFactory.Create()`

### Cache
- Cache em memória por UF (`municipalities_{UF}`)
- Expiração configurável via `CacheExpirationMinutes` no `appsettings.json`
- Primeira chamada: busca do provider (~150ms), chamadas seguintes: cache (~0ms)

### Prefixo Global de Rota
Todos os controllers recebem prefixo `api/` automaticamente via `ApiRoutePrefixConvention`. Novos controllers herdam o prefixo sem configuração extra.

### Tratamento de Exceções
Centralizado no `GlobalExceptionHandlerMiddleware`. Detalhes internos nunca são expostos ao cliente.

---

## Guia para Novos Endpoints

### Exemplo: Adicionar endpoint de Estados

```
GET /api/states
```

**1. Domain** — Criar DTO:
```csharp
// src/Domain/DTOs/StateDto.cs
public sealed record StateDto
{
    public required string Name { get; init; }
    public required string Uf { get; init; }
}
```

**2. Application** — Criar Query + Handler:
```csharp
// src/Application/Queries/GetStatesQuery.cs
public sealed record GetStatesQuery : IRequest<IEnumerable<StateDto>>;

// src/Application/Queries/GetStatesHandler.cs
internal sealed class GetStatesHandler : IRequestHandler<GetStatesQuery, IEnumerable<StateDto>>
{
    public async Task<IEnumerable<StateDto>> Handle(GetStatesQuery request, CancellationToken ct)
    {
        // implementação
    }
}
```

**3. Api** — Criar Controller:
```csharp
// src/Api/Controllers/StatesController.cs
[ApiController]
[Route("[controller]")]
public class StatesController : ControllerBase
{
    private readonly IMediator _mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetStatesQuery(), ct);
        return Ok(result);
    }
}
```

A rota será automaticamente `GET /api/states` pela convenção global.

---

## Testes

```bash
# Executar todos os testes
cd backend
dotnet test

# Executar apenas unit tests
dotnet test tests/UnitTests

# Executar apenas integration tests
dotnet test tests/IntegrationTests

# Com verbosidade
dotnet test --verbosity normal
```

| Projeto | Testes | Cobertura |
|---|---|---|
| UnitTests | 28 | Validator, Handler, Providers, Factory |
| IntegrationTests | 7 | Endpoints HTTP (200, 400, 502, paginação, content-type) |

---

## CI/CD

GitHub Actions (`.github/workflows/ci.yml`):

- **Push/PR para main** → restore, build, testes
- **Push para main** → build Docker + smoke test do container

---

## Configurações

| Chave | Default | Descrição |
|---|---|---|
| `Provider` | `BRASIL_API` | Provider de dados (`BRASIL_API` ou `IBGE`) |
| `CacheExpirationMinutes` | `30` | Tempo de expiração do cache em minutos |
