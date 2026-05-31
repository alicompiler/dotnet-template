# Dotnet Template

A .NET 10 starting point with a shared Domain/Data core exposed through both a
REST API and a GraphQL API, backed by PostgreSQL and EF Core.

## Projects

| Project            | Description                                                        |
| ------------------ | ------------------------------------------------------------------ |
| `Domain`           | Entities, domain exceptions, and persistence abstractions.         |
| `Data`             | EF Core `AppDbContext`, repositories, and migrations.              |
| `RestApi`          | ASP.NET Core controllers, FluentValidation, Scalar, problem details.|
| `GraphqlApi`       | HotChocolate query + mutation, error filter, health checks.        |
| `*.Tests`          | xUnit unit and Testcontainers-backed integration tests.            |

## Running locally

Bring up PostgreSQL and both APIs with Docker:

```bash
docker compose up --build
```

- REST API: <http://localhost:5157> (Scalar UI at `/scalar`, OpenAPI at `/openapi/v1.json`)
- GraphQL API: <http://localhost:5095/graphql>

The APIs do not auto-migrate. Apply the schema once after the database is up:

```bash
dotnet tool restore
dotnet dotnet-ef database update --project Data --startup-project Data
```

Database settings live under the `Database` section of each API's
`appsettings.json` and can be overridden with `Database__*` environment variables.

## Validation & error handling

- Requests/inputs are validated with FluentValidation (`AddValidatorsFromAssemblyContaining`).
- REST maps domain and validation exceptions to RFC 7807 problem details via a
  global `IExceptionHandler`. In `Development`, unhandled (500) exceptions are
  re-thrown so the developer exception page shows the full stack trace.
- GraphQL maps the same exceptions to error codes (`NOT_FOUND`, `VALIDATION_ERROR`)
  through `DomainErrorFilter`.

## Migrations

```bash
dotnet dotnet-ef migrations add <Name> --project Data --startup-project Data --output-dir Migrations
```

The design-time factory (`Data/AppDbContextFactory.cs`) reads configuration from
the `RestApi` project; adjust its base path if you generate migrations from a
different startup project.

## Testing

```bash
dotnet test
```

- `Data.Tests` — `ProductRepository` integration tests against a real PostgreSQL
  container.
- `RestApi.Tests` — endpoint integration tests via `WebApplicationFactory` plus a
  NetArchTest architecture rule.
- `GraphqlApi.Tests` — query/mutation integration tests via `WebApplicationFactory`.

Integration tests require a running Docker daemon (Testcontainers spins up
PostgreSQL automatically).
