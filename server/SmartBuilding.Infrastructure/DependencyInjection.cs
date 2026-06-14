using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using SmartBuilding.Domain.Interfaces;
using SmartBuilding.Infrastructure.Messaging;
using SmartBuilding.Infrastructure.Persistence;

namespace SmartBuilding.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Store enums as readable strings in MongoDB.
        ConventionRegistry.Register(
            "EnumAsString",
            new ConventionPack { new EnumRepresentationConvention(BsonType.String) },
            _ => true);

        services.Configure<MongoSettings>(configuration.GetSection("Mongo"));
        services.Configure<MqttSettings>(configuration.GetSection("Mqtt"));

        services.AddSingleton<MongoContext>();
        services.AddScoped<IReadingRepository, ReadingRepository>();
        services.AddScoped<IDeviceRepository, DeviceRepository>();
        services.AddScoped<IAlertRepository, AlertRepository>();

        services.AddHostedService<MqttIngestionService>();

        return services;
    }
}
