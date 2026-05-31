using Data;
using FluentValidation;
using GraphqlApi.Products;
using GraphqlApi.Setup;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.AddLogging();

builder.AddDatabase();

// Register all FluentValidation validators so resolvers can resolve IValidator<T> via DI.
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductInputValidator>();

builder.AddGraphQL()
    .AddTypes()
    .AddErrorFilter<DomainErrorFilter>();

builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

var app = builder.Build();

app.UseLogging();
app.MapGraphQL();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready");

app.RunWithGraphQLCommands(args);
