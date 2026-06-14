using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using SmartBuilding.Application.Telemetry;
using SmartBuilding.Domain.Enums;

namespace SmartBuilding.Infrastructure.Messaging;

/// <summary>
/// Subscribes to the MQTT broker and feeds each telemetry message into the
/// TelemetryService use-case. Reconnects automatically while the broker warms up.
/// </summary>
public class MqttIngestionService : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly MqttSettings _settings;
    private readonly ILogger<MqttIngestionService> _logger;
    private IMqttClient? _client;

    public MqttIngestionService(
        IServiceScopeFactory scopeFactory,
        IOptions<MqttSettings> settings,
        ILogger<MqttIngestionService> logger)
    {
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new MqttFactory();
        _client = factory.CreateMqttClient();
        _client.ApplicationMessageReceivedAsync += OnMessageAsync;

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(_settings.Host, _settings.Port)
            .WithClientId("smartbuilding-api")
            .Build();

        var subscribeOptions = new MqttClientSubscribeOptionsBuilder()
            .WithTopicFilter(f => f.WithTopic(_settings.Topic))
            .Build();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!_client.IsConnected)
                {
                    await _client.ConnectAsync(options, stoppingToken);
                    await _client.SubscribeAsync(subscribeOptions, stoppingToken);
                    _logger.LogInformation("Connected to MQTT broker {Host}:{Port}, subscribed to {Topic}",
                        _settings.Host, _settings.Port, _settings.Topic);
                }
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("MQTT connection issue: {Message}. Retrying…", ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task OnMessageAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        try
        {
            var payload = e.ApplicationMessage.ConvertPayloadToString();
            var dto = JsonSerializer.Deserialize<TelemetryMessage>(payload, JsonOptions);
            if (dto is null || !Enum.TryParse<SensorType>(dto.SensorType, ignoreCase: true, out var type))
                return;

            using var scope = _scopeFactory.CreateScope();
            var telemetry = scope.ServiceProvider.GetRequiredService<TelemetryService>();
            await telemetry.IngestAsync(new TelemetryInput(dto.DeviceId, dto.Room, type, dto.Value, dto.Unit));
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Failed to process MQTT message: {Message}", ex.Message);
        }
    }

    private sealed record TelemetryMessage(string DeviceId, string Room, string SensorType, double Value, string Unit);
}
