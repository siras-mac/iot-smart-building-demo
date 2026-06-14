using Microsoft.Extensions.DependencyInjection;
using SmartBuilding.Application.Devices;
using SmartBuilding.Application.Queries;
using SmartBuilding.Application.Telemetry;

namespace SmartBuilding.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<TelemetryService>();
        services.AddScoped<DeviceService>();
        services.AddScoped<QueryService>();
        return services;
    }
}
