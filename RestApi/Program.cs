using FluentValidation;
using RestApi;
using RestApi.Setup;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddLogging();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<ApiMarker>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.AddDatabase();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseLogging();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
