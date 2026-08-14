using API;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddApplicationOpenTelemetryLogging();

builder.Services
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration, builder.Environment);

var app = builder.Build();

await app.ApplyMigrationsAndSeeder();

app.UseApi();

app.Run();