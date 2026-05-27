# MiniSocial API — Answer Key alinhado com a implementação atual

Este arquivo descreve **o que está efetivamente implementado hoje na codebase** do projeto `MiniSocial API`.

Ele substitui a answer key genérica anterior por uma documentação compatível com a solução real existente no repositório.

---

## 1. Visão Geral da Solução

A solução está organizada em **quatro projetos**:

```text
MiniSocial.API
MiniSocial.Application
MiniSocial.Domain
MiniSocial.Infrastructure
```

A arquitetura implementada segue o fluxo:

```text
Controller
    ↓
Service (caso de uso)
    ↓
Repository
    ↓
EF Core ou ADO.NET
    ↓
PostgreSQL
```

### Características observadas na implementação atual

- controllers finos;
- services separados por caso de uso, com método `Execute(...)`;
- DTOs separados por contexto funcional;
- interfaces de aplicação e interfaces de repositório;
- repositories concretos com prefixo `EFC`;
- models de infraestrutura separados das entidades de domínio;
- `IUnitOfWork` + `EFCUnitOfWork` para confirmação de escritas;
- feed implementado com ADO.NET usando `Npgsql`.

---

## 2. Estrutura Atual do Projeto

```text
MiniSocial API/
├── MiniSocial.API/
│   ├── Controllers/
│   │   ├── UserController.cs
│   │   ├── PostsController.cs
│   │   ├── CommentsController.cs
│   │   ├── ReactionsController.cs
│   │   ├── FollowsController.cs
│   │   └── FeedController.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── Properties/
├── MiniSocial.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── ApplicationDependencyInjectionExtension.cs
├── MiniSocial.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Interfaces/
├── MiniSocial.Infrastructure/
│   ├── Data/
│   │   ├── MiniSocialDbContext.cs
│   │   ├── EFCUnitOfWork.cs
│   │   ├── Models/
│   │   └── Repositories/
│   └── InfrastructureDependencyInjectionExtension.cs
└── minisocial-db/
    ├── docker-compose.yml
    └── init/
        └── 01-create-tables.sql
```

---

## 3. Arquitetura e Organização por Camada

## 3.1. `MiniSocial.API`

Responsável pela exposição HTTP da aplicação.

### Controllers atualmente implementados

- `UserController`
- `PostsController`
- `CommentsController`
- `ReactionsController`
- `FollowsController`
- `FeedController`

### Padrão adotado

- `[ApiController]`
- rotas por atributo;
- retorno com `Ok(...)` e `Created(...)`;
- injeção por action com `[FromServices]`;
- uso de DTOs de request e response;
- documentação com `[Produces]` e `[ProducesResponseType]`.

Exemplo de estilo adotado:

```text
[HttpPost]
public IActionResult AddUser(
    [FromServices] ICreateUser service,
    [FromBody] CreateUserRequest request)
```

---

## 3.2. `MiniSocial.Application`

Responsável por:

- DTOs;
- interfaces de caso de uso;
- services de aplicação.

### Organização atual

Os artefatos estão separados por contexto:

- `DTOs/User`
- `DTOs/Post`
- `DTOs/Comment`
- `DTOs/Reaction`
- `DTOs/Follow`
- `DTOs/Feed`

E também por interfaces e services:

- `Interfaces/User`, `Services/User`
- `Interfaces/Post`, `Services/Post`
- `Interfaces/Comment`, `Services/Comment`
- `Interfaces/Reaction`, `Services/Reaction`
- `Interfaces/Follow`, `Services/Follow`
- `Interfaces/Feed`, `Services/Feed`

### Padrão de services atual

Cada caso de uso possui:

- uma interface própria;
- uma implementação própria;
- método principal `Execute(...)`.

Exemplos implementados:

- `CreateUserService`
- `GetAllUsersService`
- `GetUserByIdService`
- `CreatePostService`
- `GetAllPostsService`
- `GetPostByIdService`
- `GetPostsByUserIdService`
- `CreateCommentService`
- `GetCommentsByPostIdService`
- `CreateReactionService`
- `GetReactionsByPostIdService`
- `FollowUserService`
- `GetFollowingByUserIdService`
- `GetFeedByUserIdService`

---

## 3.3. `MiniSocial.Domain`

Contém o núcleo de domínio da aplicação.

### Entidades presentes

- `User`
- `Post`
- `Comment`
- `Reaction`
- `Follow`
- `FeedItem`

### Enum presente

- `ReactionType`

### Observações importantes sobre o domínio atual

- as entidades de domínio são separadas dos models EF;
- há validações simples em métodos das entidades, como `Validate()`;
- as entidades de escrita usam o padrão `TrackDbModel(...)` + `TrackId()` para recuperar o ID gerado pelo banco após `SaveChanges()`.

---

## 3.4. `MiniSocial.Infrastructure`

Responsável pela persistência e integração com PostgreSQL.

### Componentes principais

- `MiniSocialDbContext`
- `EFCUnitOfWork`
- models `EFC*`
- repositórios `EFC*Repository`
- `NpgsqlFeedRepository`

### Models EF implementados

- `EFCUser`
- `EFCPost`
- `EFCComment`
- `EFCReaction`
- `EFCFollow`

### Repositórios implementados

- `EFCUserRepository`
- `EFCPostRepository`
- `EFCCommentRepository`
- `EFCReactionRepository`
- `EFCFollowRepository`
- `NpgsqlFeedRepository`

---

## 4. Endpoints Atualmente Implementados

## 4.1. Users

```http
POST /api/users
GET /api/users
GET /api/users/{userId}
```

## 4.2. Posts

```http
POST /api/posts
GET /api/posts
GET /api/posts/{postId}
GET /api/posts/user/{userId}
```

## 4.3. Comments

```http
POST /api/comments
GET /api/posts/{postId}/comments
```

## 4.4. Reactions

```http
POST /api/reactions
GET /api/posts/{postId}/reactions
```

## 4.5. Follows

```http
POST /api/follows
GET /api/users/{userId}/following
```

## 4.6. Feed

```http
GET /api/feed/{userId}
```

---

## 5. DTOs Atuais

## 5.1. Requests

Atualmente existem os seguintes DTOs de entrada:

- `CreateUserRequest`
- `CreatePostRequest`
- `CreateCommentRequest`
- `CreateReactionRequest`
- `FollowUserRequest`

## 5.2. Responses

Atualmente existem os seguintes DTOs de saída:

- `CreateUserResponse`
- `GetUserByIdResponse`
- `UserResponse`
- `PostResponse`
- `CommentResponse`
- `ReactionResponse`
- `FollowResponse`
- `FeedItemResponse`

### Observação

A codebase preserva DTOs específicos já existentes para usuários, como:

- `CreateUserResponse`
- `GetUserByIdResponse`

Além disso, usa `UserResponse` nos cenários de listagem.

---

## 6. Regras de Negócio Implementadas

## 6.1. Users

Validações implementadas:

- `Name` obrigatório;
- `Username` obrigatório;
- `Email` obrigatório;
- `Username` único;
- `Email` único.

As checagens de unicidade são feitas em `CreateUserService` com apoio de:

- `IUserRepository.UsernameExists(...)`
- `IUserRepository.EmailExists(...)`

## 6.2. Posts

Validações implementadas:

- usuário precisa existir;
- `Content` obrigatório.

## 6.3. Comments

Validações implementadas:

- post precisa existir;
- usuário precisa existir;
- `Content` obrigatório.

## 6.4. Reactions

Validações implementadas:

- post precisa existir;
- usuário precisa existir;
- usuário não pode reagir mais de uma vez ao mesmo post;
- tipo deve ser válido conforme `ReactionType`.

## 6.5. Follows

Validações implementadas:

- follower precisa existir;
- followed precisa existir;
- um usuário não pode seguir a si mesmo;
- um usuário não pode seguir o mesmo usuário mais de uma vez.

---

## 7. Entity Framework Core na Implementação Atual

O EF Core é usado para toda a persistência comum da API.

### Arquivos centrais

- `MiniSocial.Infrastructure/Data/MiniSocialDbContext.cs`
- `MiniSocial.Infrastructure/Data/EFCUnitOfWork.cs`
- `MiniSocial.Infrastructure/Data/Repositories/EFC*.cs`

### `DbSet`s atualmente expostos

```csharp
public DbSet<EFCUser> Users { get; set; }
public DbSet<EFCPost> Posts { get; set; }
public DbSet<EFCComment> Comments { get; set; }
public DbSet<EFCReaction> Reactions { get; set; }
public DbSet<EFCFollow> Follows { get; set; }
```

### Configurações implementadas no `MiniSocialDbContext`

- chave primária para todos os models;
- índices únicos para `Username` e `Email` em `users`;
- índice único composto em `reactions` para `(UserId, PostId)`;
- índice único composto em `follows` para `(FollowerId, FollowedId)`;
- relacionamento de posts com users;
- relacionamento de comments com posts e users;
- relacionamento de reactions com posts e users;
- relacionamento de follows com users;
- conversão do enum `ReactionType` para string no banco.

### Escrita com `IUnitOfWork`

As operações de escrita seguem o padrão:

```text
Service -> Repository.Create(...) -> IUnitOfWork.Commit() -> TrackId()
```

Esse padrão é usado em criações como:

- usuário;
- post;
- comentário;
- reação;
- follow.

---

## 8. ADO.NET na Implementação Atual

O ADO.NET é usado **somente** no endpoint de feed.

### Arquivo responsável

- `MiniSocial.Infrastructure/Data/Repositories/NpgsqlFeedRepository.cs`

### Elementos utilizados

A implementação atual usa exatamente:

- `NpgsqlConnection`
- `NpgsqlCommand`
- `NpgsqlDataReader`
- SQL manual parametrizada
- parâmetro `@userId`

### Objetivo da query

Retornar os posts dos usuários seguidos pelo usuário informado, incluindo:

- `postId`
- `username`
- `content`
- `createdAt`
- `commentsCount`
- `reactionsCount`

### Características da consulta atual

- ordenação por `p.created_at DESC`;
- `LEFT JOIN` com comentários e reações;
- `COUNT(DISTINCT ...)` para evitar contagens duplicadas;
- cast para `int` nas contagens retornadas.

---

## 9. Registro de Dependências Atual

## 9.1. Application

Em `ApplicationDependencyInjectionExtension`, os casos de uso são registrados com `AddScoped`.

Exemplos:

```csharp
service.AddScoped<ICreateUser, CreateUserService>();
service.AddScoped<ICreatePost, CreatePostService>();
service.AddScoped<IGetFeedByUserId, GetFeedByUserIdService>();
```

## 9.2. Infrastructure

Em `InfrastructureDependencyInjectionExtension`, são registrados:

- `MiniSocialDbContext` com `UseNpgsql(...)`;
- repositórios EF;
- repositório de feed ADO.NET;
- `IUnitOfWork`.

Exemplos:

```csharp
services.AddScoped<IUserRepository, EFCUserRepository>();
services.AddScoped<IPostRepository, EFCPostRepository>();
services.AddScoped<IFeedRepository>(_ => new NpgsqlFeedRepository(connectionString));
services.AddScoped<IUnitOfWork, EFCUnitOfWork>();
```

---

## 10. Program.cs Atual

O `Program.cs` atual mantém a composição enxuta da API:

- adiciona controllers;
- adiciona Swagger;
- chama `AddInfrastructure(builder.Configuration)`;
- chama `AddApplication()`;
- mapeia controllers.

Resumo da composição:

```csharp
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
```

---

## 11. Configuração do Banco na Codebase Atual

## 11.1. Connection string

Arquivo:

- `MiniSocial.API/appsettings.json`

Valor atual:

```text
Host=localhost;Port=5432;Database=minisocial_db;Username=minisocial_user;Password=minisocial_password
```

## 11.2. Docker Compose

Arquivo:

- `minisocial-db/docker-compose.yml`

Características atuais:

- imagem `postgres:15`;
- container `minisocial-postgres`;
- porta `5432` exposta;
- volume persistente;
- montagem de `./init` em `/docker-entrypoint-initdb.d`.

## 11.3. Script SQL

Arquivo:

- `minisocial-db/init/01-create-tables.sql`

O script cria:

- `users`
- `posts`
- `comments`
- `reactions`
- `follows`

Também define:

- `UNIQUE` para username e email;
- FKs com `ON DELETE CASCADE`;
- `CHECK` para evitar auto-follow;
- `UNIQUE` em reações por usuário/post;
- `UNIQUE` em follows por follower/followed.

---

## 12. Como Executar o Projeto Atual

## 12.1. Subir o banco

```powershell
Set-Location "C:\Users\anton\lse\denken\modulo-3\aula03\MiniSocial API\minisocial-db"
docker compose up -d
```

## 12.2. Restaurar e compilar a solução

```powershell
Set-Location "C:\Users\anton\lse\denken\modulo-3\aula03\MiniSocial API"
dotnet restore "MiniSocial.API.sln"
dotnet build "MiniSocial.API.sln"
```

## 12.3. Executar a API

```powershell
Set-Location "C:\Users\anton\lse\denken\modulo-3\aula03\MiniSocial API\MiniSocial.API"
dotnet run --urls http://localhost:5164
```

## 12.4. Abrir Swagger

```text
http://localhost:5164/swagger
```

---

## 13. Fluxo de Teste Validado na Implementação Atual

O fluxo principal já foi validado com sucesso contra a API em execução.

### Sequência testada

1. criar Maria;
2. criar João;
3. João criar um post;
4. Maria seguir João;
5. Maria acessar o feed.

### Resultado observado

- usuários criados com sucesso;
- post criado com sucesso;
- follow criado com sucesso;
- feed retornando o post seguido.

Também foram validados:

- criação de comentário;
- listagem de comentários por post;
- criação de reação;
- listagem de reações por post;
- atualização das contagens no feed.

---

## 14. Onde EF Core é Usado

Na codebase atual, o EF Core é usado em:

- `MiniSocialDbContext`
- `EFCUserRepository`
- `EFCPostRepository`
- `EFCCommentRepository`
- `EFCReactionRepository`
- `EFCFollowRepository`
- `EFCUnitOfWork`

Responsabilidades principais:

- mapear models `EFC*` para as tabelas do PostgreSQL;
- gravar novos registros;
- consultar usuários, posts, comentários, reações e follows;
- validar existência e unicidade;
- ordenar dados em listagens.

---

## 15. Onde ADO.NET é Usado

Na codebase atual, o ADO.NET é usado em:

- `NpgsqlFeedRepository`

O endpoint que usa esse repositório é:

```http
GET /api/feed/{userId}
```

Esse endpoint usa:

- `NpgsqlConnection`
- `NpgsqlCommand`
- `NpgsqlDataReader`
- SQL parametrizada com `@userId`

---

## 16. Diferenças em Relação à Answer Key Genérica Anterior

A implementação real **não** segue a estrutura antiga baseada em:

- um `SocialService` único;
- um `ISocialRepository` único;
- entidades de domínio diretamente ligadas ao EF Core;
- controllers por construtor consumindo um único service.

Em vez disso, a codebase atual usa:

- services por caso de uso;
- interfaces por caso de uso;
- repositórios específicos por agregado/contexto;
- models EF separados das entidades de domínio;
- `IUnitOfWork`;
- controllers com `[FromServices]`.

Este README foi atualizado justamente para refletir esse desenho real.
