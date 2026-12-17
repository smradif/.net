# 101 API

A .NET 10 minimal API demonstrating user registration and JWT login, Entity Framework Core with SQL Server, and Factory, Pipeline, and Strategy design patterns. The API project is `101\101.API.csproj`.

## Requirements and local setup

- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- The `dotnet-ef` command-line tool for managing migrations (`dotnet tool install --global dotnet-ef`, if it is not already installed)

The API reads its database connection string from `ConnectionStrings:101App` and its JWT signing key from `Jwt:SigningKey`. Keep both out of source control. For local development, set them with User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:101App" "Server=(localdb)\MSSQLLocalDB;Database=101App;Trusted_Connection=True;TrustServerCertificate=True" --project 101\101.API.csproj
dotnet user-secrets set "Jwt:SigningKey" "Replace-with-a-unique-random-key-of-at-least-32-characters" --project 101\101.API.csproj
```

Use a unique, securely generated signing key of at least 32 characters; do not use the example placeholder in a real environment. In production, supply the connection string through `ConnectionStrings__101App` and the signing key through `Jwt__SigningKey` environment variables.

## Distributed Caching with Fusion and Redis

The API uses **FusionCache** with **Redis** as a distributed cache backplane for improved performance and multi-instance synchronization.

### Requirements

- Docker and Docker Compose (for running Redis locally)
- Or a Redis server instance accessible from the application

### Local Setup

Start Redis in Docker using the included `docker-compose.yaml`:

```powershell
docker-compose up -d
```

This starts a Redis instance on `localhost:6379`. Configure the Redis connection string in User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379" --project 101\101.API.csproj
```

**Important:** Use `localhost` when running the application on your host machine. If the application runs inside a Docker container, use the service name `redis:6379` instead.

### How Caching Works

**FusionCache** combines:
- **L1 Cache**: In-process memory cache for ultra-fast access
- **L2 Cache**: Distributed Redis cache for multi-instance synchronization
- **Backplane**: Redis pub/sub for real-time cache invalidation across instances

The cache is configured in `Infrastructure/DependencyInjection.cs`:

```csharp
services.AddFusionCache()
    .WithDefaultEntryOptions(options =>
    {
        options.Duration = TimeSpan.FromMinutes(5);                    // L1 duration
        options.DistributedCacheDuration = TimeSpan.FromMinutes(5);    // L2 duration
    })
    .WithSerializer(new FusionCacheSystemTextJsonSerializer())
    .WithDistributedCache(options => new RedisCache(new RedisCacheOptions
    {
        Configuration = connectionString
    }))
    .WithBackplane(new RedisBackplane(new RedisBackplaneOptions
    {
        Configuration = connectionString
    }));
```

### Using FusionCache in Features

The `IFusionRepository` interface provides cache-aware data access. Inject it into handlers and endpoints:

```csharp
public class GetCompanyHandler(IFusionRepository repository)
    : IRequestHandler<GetCompanyQuery, CompanyDto>
{
    public async Task<CompanyDto> Handle(GetCompanyQuery request, CancellationToken ct)
    {
        var company = await repository.GetCompanyByIdAsync(request.Id, ct);
        return company.ToDto();
    }
}
```

The `FusionRepository` automatically caches queries with configurable TTL and handles invalidation when data changes.

### Production Deployment

In production, supply the Redis connection string through the `ConnectionStrings__Redis` environment variable. Redis should be deployed as a managed service (e.g., Azure Cache for Redis, AWS ElastiCache) or in a containerized environment with proper persistence and clustering.

Apply the current database migrations, then start the API:

```powershell
dotnet ef database update --project 101\101.API.csproj
dotnet run --project 101\101.API.csproj
```

The HTTP launch profile listens at `http://localhost:5249`; the HTTPS profile also listens at `https://localhost:7151`. The `.http` files use the HTTP URL by default. OpenAPI is mapped in the Development environment.

## Scalar OpenAPI

The app supports Scalar for interactive OpenAPI documentation. In the Development environment, Scalar is available at `http://localhost:5249/scalar/v1` (or at the equivalent HTTPS launch URL) and the generated OpenAPI document is available at `/openapi/v1.json`. Scalar is enabled through `Scalar.AspNetCore`, `AddOpenApi`, `MapOpenApi`, and `MapScalarApiReference`.

## Registration and Entity Framework Core

Registration is exposed as `POST /api/auth/register`. The endpoint sends a `RegisterCommand` through MediatR to `RegisterHandler`. FluentValidation checks the email, name, and password before the handler runs. The handler:

1. Trims and lowercases the email and checks `AppDbContext.Users` for an existing account.
2. Builds a `User` entity with a new GUID, normalized email, trimmed full name, creation timestamp, and password hash. `IPasswordHasher<User>` hashes the password; the plain-text password is not stored.
3. Adds the entity to the EF Core context and calls `SaveChangesAsync`, which inserts the row into SQL Server.

A successful request returns `201 Created` with the user's ID, email, and name (not the password or hash). If the email already exists, the endpoint responds with `409 Conflict`. The database also has a unique index on `Users.Email`, providing a database-level uniqueness constraint.

`AppDbContext` exposes the `Users` set and loads entity configuration from the assembly. `UserConfiguration` maps the entity to the `Users` table and sets column lengths and the unique email index.

## Login and access tokens

Login is exposed as `POST /api/auth/login`. `LoginHandler` normalizes the email, finds the account through EF Core, and verifies the submitted password against the stored password hash. It returns the same `401 Unauthorized` response for an unknown email or invalid password. On success, `ITokenService` creates a signed JWT containing the user's subject ID, email, and name, along with issuer, audience, issued-at, and expiry claims. The response includes the token, `Bearer` token type, and UTC expiry time.

JWT settings such as issuer, audience, and expiry are in the `Jwt` configuration section; the signing key is supplied through secrets or environment configuration. Bearer-token validation checks the signature, issuer, audience, and lifetime. For an endpoint that requires authentication, send the token as `Authorization: Bearer <access-token>`.

## Database migrations

EF Core migrations are versioned changes to the database schema derived from the EF model. They let developers apply schema changes consistently without manually recreating the database. This repository includes `InitialMigration`, which creates the `Users` table and unique email index, and `AppDbContextModelSnapshot`, which records the model state used to scaffold later migrations.

Migrations are not automatically applied by application startup. Apply them explicitly with:

```powershell
dotnet ef database update --project 101\101.API.csproj
```

After changing an entity or its EF configuration, create and apply a migration:

```powershell
dotnet ef migrations add DescribeYourChange --project 101\101.API.csproj
dotnet ef database update --project 101\101.API.csproj
```

Review generated migration files before applying them, especially for destructive operations. To roll back to an earlier migration, use `dotnet ef database update <PreviousMigrationName> --project 101\101.API.csproj`; to remove the most recent migration that has not been applied, use `dotnet ef migrations remove --project 101\101.API.csproj`.

## Design patterns

Pattern endpoints are grouped under `/api/design-patterns` and dispatched through MediatR request handlers. The examples are in `Features\DesignPatterns` and their supporting implementations are in `Infrastructure\DesignPatterns`.

### Factory — `POST /api/design-patterns/factory`

`FactoryHandler` depends on `ICompanyFactory` instead of directly constructing company types. `CompanyFactory` chooses and resolves the matching `ICompany` implementation for the requested name: `Microsoft` or `Apple`. This keeps the selection and object creation in one place. An unsupported name produces a conflict response. Try the sample requests in `DesignPatterns.http`.

### Pipeline — `POST /api/design-patterns/pipeline`

`PipelineHandler` maps the request to `MoneyTransferData`, resolves all registered `IRule` implementations, sorts them by `Order`, and runs them in sequence. It stops at the first failed rule and returns its validation message; when all rules pass, it returns a transfer link. The current rules run in this order:

1. Country: allows USA, Canada, and UK.
2. Age: requires at least 18.
3. Amount: requires an amount greater than 5.
4. Currency: allows USD, EUR, and GBP.
5. Name: requires a non-blank name.

Rules are discovered and registered as transient services through `AddMoneyTransferRules`, so adding another `IRule` implementation makes it available to the pipeline. The sample success and failure payloads are in `DesignPatterns.http`.

### Strategy — `POST /api/design-patterns/strategy`

`StrategyHandler` selects an `IPaymentHandler` using the request's `PaymentMethod`. The payment implementations each provide their own `CalculateAmount` behavior and are registered as keyed services by payment method. This keeps the selection mechanism separate from the individual payment calculations. The current examples cover Visa, MasterCard, and debit card; an unknown or unsupported method is rejected. Try the sample requests in `DesignPatterns.http`.

### Repository — `POST /api/design-patterns/company` and `GET /api/design-patterns/company/{id}`

The Repository design pattern separates application queries and commands from Entity Framework Core data-access details. `ICompanyRepository` defines the company data operations, and `CompanyRepository` implements them with `AppDbContext` for lookups, inserts, and removals. MediatR handlers depend on `ICompanyRepository`, so the endpoints do not access the EF Core context directly:

- `POST /api/design-patterns/company` adds a company and returns `200 OK` or a conflict response.
- `GET /api/design-patterns/company/{id}` returns a company by ID or a conflict response when the company is not found.

## Testing requests with the `.http` files

The repository includes `Auth.http`, `DesignPatterns.http`, and `HttpClient.http`. Open a file in Visual Studio and use the request-level **Send Request** action (or the equivalent REST Client action in an editor that supports `.http` files). Each request is separated by a `###` line, and `@baseUrl` sets the API address. Start the API first; update `@baseUrl` if you use a different launch profile or port.

- `Auth.http` exercises registration, duplicate registration, invalid login, and successful login. Run registration before the login examples, and use the same credentials for each request.
- `DesignPatterns.http` exercises successful and unsupported Factory/Strategy cases and Pipeline validation failures and success.
- `HttpClient.http` contains examples for the external holidays service and other HTTP-client flows. External requests depend on the configured services being reachable. Requests that show `Authorization: ******` use a placeholder: replace it with `Bearer <access-token>` when testing an authenticated endpoint. Obtain the token from a successful login response first.

The files are request collections for manual testing, not an automated test suite. Be aware that the registration sample uses a fixed email; change it or remove the existing database row before repeating the successful-registration request.
