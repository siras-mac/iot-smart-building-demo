using SmartBuilding.Domain.Entities;

namespace SmartBuilding.Domain.Interfaces;

public interface IReadingRepository
{
    Task AddAsync(SensorReading reading, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SensorReading>> GetHistoryAsync(string deviceId, int limit, CancellationToken cancellationToken = default);
}

public interface IDeviceRepository
{
    Task<Device?> GetAsync(string id, CancellationToken cancellationToken = default);
    Task UpsertAsync(Device device, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Device>> ListAsync(CancellationToken cancellationToken = default);
}

public interface IAlertRepository
{
    Task AddAsync(Alert alert, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Alert>> RecentAsync(int limit, CancellationToken cancellationToken = default);
}
