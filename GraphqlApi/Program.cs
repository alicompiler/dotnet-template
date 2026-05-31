using GraphqlApi.Setup;

var builder = WebApplication.CreateBuilder(args);

builder.AddGraphQL().AddTypes();

builder.AddDatabase();

var app = builder.Build();

app.MapGraphQL();
app.RunWithGraphQLCommands(args);
