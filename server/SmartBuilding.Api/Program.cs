using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;
using SmartBuilding.Api.Hubs;
using SmartBuilding.Api.Middleware;
using SmartBuilding.Api.Realtime;
using SmartBuilding.Application;
using SmartBuilding.Domain.Interfaces;
using SmartBuilding.Infrastructure;
using SmartBuilding.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IRealtimeNotifier, SignalRNotifier>();

// Serialise enums as strings over both SignalR and REST so the client gets readable values.
builder.Services.AddSignalR()
    .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => o.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Smart Building Demo API",
    Version = "v1",
    Description = "Demo / reference implementation inspired by smart-building/IoT work — not company code."
}));

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5175", "http://localhost:8086" };
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

await InitializeAsync(app);

app.UseMiddleware<ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();
app.MapHub<TelemetryHub>("/hubs/telemetry");
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();

// Seed devices once MongoDB is reachable.
static async Task InitializeAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var ctx = scope.ServiceProvider.GetRequiredService<MongoContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    for (var attempt = 1; attempt <= 12; attempt++)
    {
        try
        {
            await DeviceSeed.SeedAsync(ctx);
            logger.LogInformation("Device catalogue seeded.");
            return;
        }
        catch (Exception ex) when (attempt < 12)
        {
            logger.LogWarning("MongoDB not ready (attempt {Attempt}/12): {Message}", attempt, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}

public partial class Program { }
