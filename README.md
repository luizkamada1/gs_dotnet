````markdown
# JobMatchApi – Futuro do Trabalho (API .NET + Oracle)

Este repositório contém a **JobMatchApi**, uma API RESTful desenvolvida em **.NET 8** que representa o backend de uma solução voltada ao tema **“O Futuro do Trabalho”**, atendendo aos requisitos da disciplina **ADVANCED BUSINESS DEVELOPMENT WITH .NET**.

A proposta é uma plataforma (aplicativo + web) que conecta pessoas a vagas de emprego com base na **compatibilidade entre seu perfil profissional** (currículo, experiências, habilidades, objetivos de carreira) e os **requisitos das vagas**. A API aqui implementada cuida do recurso principal:

- **Jobs (vagas)**: CRUD completo em uma API versionada (`/api/v1` e `/api/v2`), com paginação, HATEOAS, integração com banco Oracle via Entity Framework Core e testes de integração com xUnit.

---

## 1. Arquitetura Geral da Solução

### 1.1. Tecnologias utilizadas

- **.NET 8 Web API**
- **Entity Framework Core**
  - Provider **Oracle.EntityFrameworkCore** para produção
  - Provider **InMemory** para desenvolvimento e testes
- **Oracle Database** (Oracle SQL Developer)
- **xUnit** para testes automatizados
- **Swagger / OpenAPI** para documentação e testes de endpoints
- **Health Checks** + **logging** + middleware de **tracing**

### 1.2. Estrutura do repositório

```text
/JobMatchApiSimple
  ├── JobMatchApi/            # Projeto principal da API
  │   ├── Controllers/        # Controllers (JobsController, JobsV2Controller)
  │   ├── Data/               # AppDbContext (mapeamento EF Core)
  │   ├── Models/             # Entidade Job
  │   ├── Responses/          # PagedResponse<T>, LinkDto (HATEOAS)
  │   ├── appsettings.json    # Connection Strings, Logging, etc.
  │   ├── JobMatchApi.csproj
  │   └── Program.cs
  │
  ├── JobMatchApi.Tests/      # Testes de integração com xUnit
  │   ├── JobMatchApi.Tests.csproj
  │   └── JobEndpointTests.cs
  │
  └── README.md               # Este arquivo
````

---

## 2. Requisitos da Disciplina e Como Foram Atendidos

### 2.1. Boas Práticas REST

**Funcionalidades implementadas:**

* Uso correto dos verbos HTTP no recurso `Jobs`:

  * `GET /api/v1/jobs` – lista paginada de vagas
  * `GET /api/v1/jobs/{id}` – busca uma vaga específica
  * `POST /api/v1/jobs` – cria uma nova vaga
  * `PUT /api/v1/jobs/{id}` – atualiza uma vaga existente
  * `DELETE /api/v1/jobs/{id}` – exclui uma vaga
* **Status codes** adequados:

  * `200 OK`, `201 Created`, `204 NoContent`, `400 BadRequest`, `404 NotFound`
* **Paginação**:

  * Via query string: `GET /api/v1/jobs?pageNumber=1&pageSize=10`
  * Implementada em `JobsController` com `Skip`/`Take`
* **HATEOAS**:

  * Resposta paginada no tipo `PagedResponse<Job>` contendo:

    * Lista de itens (`Items`)
    * Metadados de paginação (`PageNumber`, `PageSize`, `TotalItems`, `TotalPages`)
    * Lista de links (`Links`) com `self`, `next`, `prev`, representados por `LinkDto`

### 2.2. Monitoramento e Observabilidade

* **Health Check**:

  * Endpoint: `GET /health`
  * Configurado em `Program.cs` com:

    * `builder.Services.AddHealthChecks()`
    * `app.MapHealthChecks("/health")`
* **Logging**:

  * Configuração de logging em `Program.cs`:

    * `builder.Logging.ClearProviders();`
    * `builder.Logging.AddConsole();`
  * Logs de requisição/resposta via middleware customizado:

    * Tempo de execução da requisição
    * Path, método HTTP e status code
  * Logs adicionais em `JobsController` (por exemplo, em `GetById`)
* **Tracing simples**:

  * Middleware registra início e fim de cada requisição, simulando um fluxo de tracing
  * Pode ser facilmente estendido para ferramentas como Application Insights / OpenTelemetry

### 2.3. Versionamento da API

* **Estratégia de versionamento por rota**:

  * **v1**: `/api/v1/jobs`

    * CRUD completo
    * Paginação
    * HATEOAS
  * **v2**: `/api/v2/jobs`

    * Exemplo de segunda versão com contrato ligeiramente diferente:

      * Retorna metadado `ApiVersion = "2.0"`
      * Inclui `X-Total-Count` no cabeçalho da resposta com o total de registros
* O versionamento está **explicitamente documentado neste README**, conforme solicitado.

### 2.4. Integração e Persistência

* **Banco de dados relacional (Oracle)**:

  * Connection string configurada em `JobMatchApi/appsettings.json` na chave `OracleConnection`.
  * Uso do provider `Oracle.EntityFrameworkCore` para acesso ao banco.
* **Entity Framework Core com Migrations**:

  * Pacotes configurados no `.csproj`:

    * `Microsoft.EntityFrameworkCore`
    * `Microsoft.EntityFrameworkCore.Design`
    * `Oracle.EntityFrameworkCore`
  * `AppDbContext` mapeia a entidade `Job` para a tabela `JOBS`.
  * Seed de dados incluído em `OnModelCreating` para facilitar testes.
  * Exemplo de uso das migrations:

    ```bash
    # Dentro da pasta JobMatchApi
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```

### 2.5. Testes Integrados com xUnit

* Projeto de testes: **JobMatchApi.Tests**

  * Utiliza:

    * **xUnit** (`xunit`, `xunit.runner.visualstudio`)
    * **Microsoft.AspNetCore.Mvc.Testing** (WebApplicationFactory)
    * **Microsoft.EntityFrameworkCore.InMemory** (banco em memória)
* Estratégia:

  * Sobrescreve a configuração de `AppDbContext` para usar **InMemory** nos testes, evitando dependência de Oracle.
* Testes implementados:

  * `GetJobs_ReturnsSuccess` – valida que `GET /api/v1/jobs` retorna `200 OK`.
  * `HealthEndpoint_ReturnsSuccess` – valida que `GET /health` retorna `200 OK`.

---

## 3. Configuração de Banco de Dados

### 3.1. Connection String do Oracle

No arquivo `JobMatchApi/appsettings.json`:

```json
"ConnectionStrings": {
  "OracleConnection": "User Id=RMXXXXXX;Password=SENHA;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=SEU_HOST)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=SEU_SERVICE)))"
}
```

Substituir:

* `RMXXXXXX` → usuário Oracle
* `SENHA` → senha Oracle
* `SEU_HOST` → IP ou hostname do servidor Oracle (ex.: `localhost`, `192.168.0.10`, etc.)
* `SEU_SERVICE` → nome do serviço (ex.: `XE`, `XEPDB1`, `FIAP`, etc.)

### 3.2. Criação das tabelas via EF Core (Migrations)

Com a connection string devidamente configurada e Oracle acessível:

```bash
cd JobMatchApi

# (se ainda não tiver migration criada)
dotnet ef migrations add InitialCreate

# aplica as migrations no Oracle
dotnet ef database update
```

Isso criará a tabela `JOBS` no banco Oracle com o schema esperado pela aplicação.

---

## 4. Ambiente de Desenvolvimento vs Produção

A API foi configurada para facilitar **desenvolvimento local** e, ao mesmo tempo, atender ao requisito de uso de **Oracle em produção**.

### 4.1. Development (InMemory)

No ambiente **Development**, a API usa **EF Core InMemory**:

* Não é necessário Oracle instalado para rodar e testar os endpoints.
* Útil para desenvolvimento, testes rápidos e demonstrações.

Para rodar em **Development**:

#### macOS / Linux

```bash
cd JobMatchApi

export ASPNETCORE_ENVIRONMENT=Development
dotnet run
```

#### Windows (PowerShell)

```powershell
cd JobMatchApi

setx ASPNETCORE_ENVIRONMENT Development
dotnet run
```

A API ficará disponível em:

* `http://localhost:5000`
* Swagger: `http://localhost:5000/swagger`
* Health: `http://localhost:5000/health`

> Em Development, os dados são armazenados em memória (InMemory). Ao reiniciar a API, os dados se perdem.

### 4.2. Produção (Oracle)

Em outros ambientes (ex.: Production), a API utiliza **Oracle**:

```csharp
// Pseudo-código do Program.cs
if (builder.Environment.IsDevelopment())
{
    // InMemory (desenvolvimento)
    options.UseInMemoryDatabase("JobMatchDevDb");
}
else
{
    // Oracle (produção)
    options.UseOracle(connectionString);
}
```

Para rodar apontando para Oracle (Production):

```bash
cd JobMatchApi

# Garante que NÃO está em Development
unset ASPNETCORE_ENVIRONMENT    # macOS/Linux

# ou força explicitamente Production
ASPNETCORE_ENVIRONMENT=Production dotnet run
```

Agora todas as operações de CRUD em `Jobs` irão impactar diretamente o banco Oracle configurado em `appsettings.json`.

---

## 5. Como Rodar o Projeto

### 5.1. Pré-requisitos

* **.NET 8 SDK** instalado
* Acesso a um banco **Oracle** (para modo produção)
* Ferramenta de gerenciamento (opcional): **Oracle SQL Developer** ou similar

### 5.2. Passo a passo (Development – InMemory)

1. Clonar o repositório:

   ```bash
   git clone <<<URL_DO_SEU_REPOSITORIO_GITHUB>>>
   cd JobMatchApiSimple
   ```

2. Entrar no projeto da API e restaurar pacotes:

   ```bash
   cd JobMatchApi
   dotnet restore
   ```

3. Rodar em modo Development (InMemory):

   ```bash
   export ASPNETCORE_ENVIRONMENT=Development  # macOS/Linux
   # ou: setx ASPNETCORE_ENVIRONMENT Development  (Windows PowerShell)

   dotnet run
   ```

4. Acessar:

   * Swagger: `http://localhost:5000/swagger`
   * Health: `http://localhost:5000/health`

### 5.3. Passo a passo (Produção – Oracle)

1. Ajustar a `OracleConnection` no `appsettings.json`.

2. Aplicar migrations:

   ```bash
   cd JobMatchApi
   dotnet ef migrations add InitialCreate    # se necessário
   dotnet ef database update
   ```

3. Rodar em ambiente não-Development:

   ```bash
   ASNETCORE_ENVIRONMENT=Production dotnet run
   ```

4. Validar impacto no banco:

   * Executar um POST para criar uma vaga
   * No Oracle, rodar:

     ```sql
     SELECT * FROM JOBS;
     ```

---

## 6. Testes de API – Exemplos de Requisições

### 6.1. Health Check

```bash
curl "http://localhost:5000/health"
```

### 6.2. Listar vagas (paginação + HATEOAS)

```bash
curl "http://localhost:5000/api/v1/jobs?pageNumber=1&pageSize=5"
```

### 6.3. Buscar vaga por ID

```bash
curl "http://localhost:5000/api/v1/jobs/1"
```

### 6.4. Criar uma vaga (POST)

```bash
curl -X POST "http://localhost:5000/api/v1/jobs" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Cientista de Dados Júnior",
    "description": "Atuar na análise de dados para recomendações de carreira.",
    "requiredSkills": "Python; Machine Learning; SQL",
    "workMode": "Remoto",
    "location": "São Paulo - SP"
  }'
```

### 6.5. Atualizar uma vaga (PUT)

```bash
curl -X PUT "http://localhost:5000/api/v1/jobs/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "title": "Desenvolvedor .NET Júnior (Atualizado)",
    "description": "Atualização da descrição.",
    "requiredSkills": ".NET; C#; REST",
    "workMode": "Híbrido",
    "location": "São Paulo - SP"
  }'
```

### 6.6. Deletar uma vaga (DELETE)

```bash
curl -X DELETE "http://localhost:5000/api/v1/jobs/1"
```

### 6.7. Versão 2 da API

```bash
curl "http://localhost:5000/api/v2/jobs"
```

---

## 7. Como Rodar os Testes (xUnit)

Na raiz:

```bash
cd JobMatchApi.Tests
dotnet test
```

* Os testes utilizam **WebApplicationFactory<Program>** para subir a API em memória.
* O banco é **InMemory**, não exige Oracle para os testes.

---

## 8. Deploy da API

> Ajustar esta seção com os dados reais do seu deploy.

* **Repositório**:
  `<<<URL_DO_SEU_REPOSITORIO_GITHUB>>>`

* **URL do deploy da API** (exemplos):
  `https://<<<SEUAPP>>>.azurewebsites.net`
  ou
  `https://<<<SEU_DEPLOY>>>.onrender.com`

* **Endpoints principais em produção**:

  * `GET /health`
  * `GET /api/v1/jobs`
  * `GET /api/v2/jobs`
  * `POST /api/v1/jobs`
  * Swagger (se habilitado no deploy): `/swagger`

---

## 9. Vídeo de Demonstração

* **Link do vídeo**:
  `<<<URL_DO_VIDEO_YOUTUBE_OU_EQUIVALENTE>>>`
  
```
