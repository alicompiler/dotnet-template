using RestApi.Setup;

var builder = WebApplication.CreateBuilder(args);

builder.AddLogging();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.AddDatabase();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseLogging();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
