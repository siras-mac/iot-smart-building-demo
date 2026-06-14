using MongoDB.Driver;
using SmartBuilding.Domain.Entities;
using SmartBuilding.Domain.Interfaces;

namespace SmartBuilding.Infrastructure.Persistence;

public class ReadingRepository : IReadingRepository
{
    private readonly IMongoCollection<SensorReading> _collection;

    public ReadingRepository(MongoContext context)
        => _collection = context.Database.GetCollection<SensorReading>("readings");

    public Task AddAsync(SensorReading reading, CancellationToken cancellationToken = default)
        => _collection.InsertOneAsync(reading, cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<SensorReading>> GetHistoryAsync(string deviceId, int limit, CancellationToken cancellationToken = default)
    {
        var latest = await _collection
            .Find(r => r.DeviceId == deviceId)
            .SortByDescending(r => r.TimestampUtc)
            .Limit(limit)
            .ToListAsync(cancellationToken);

        latest.Reverse(); // return ascending for charting
        return latest;
    }
}

public class DeviceRepository : IDeviceRepository
{
    private readonly IMongoCollection<Device> _collection;

    public DeviceRepository(MongoContext context)
        => _collection = context.Database.GetCollection<Device>("devices");

    public Task<Device?> GetAsync(string id, CancellationToken cancellationToken = default)
        => _collection.Find(d => d.Id == id).FirstOrDefaultAsync(cancellationToken)!;

    public Task UpsertAsync(Device device, CancellationToken cancellationToken = default)
        => _collection.ReplaceOneAsync(
            d => d.Id == device.Id, device, new ReplaceOptions { IsUpsert = true }, cancellationToken);

    public async Task<IReadOnlyList<Device>> ListAsync(CancellationToken cancellationToken = default)
        => await _collection.Find(_ => true).SortBy(d => d.Room).ToListAsync(cancellationToken);
}

public class AlertRepository : IAlertRepository
{
    private readonly IMongoCollection<Alert> _collection;

    public AlertRepository(MongoContext context)
        => _collection = context.Database.GetCollection<Alert>("alerts");

    public Task AddAsync(Alert alert, CancellationToken cancellationToken = default)
        => _collection.InsertOneAsync(alert, cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<Alert>> RecentAsync(int limit, CancellationToken cancellationToken = default)
        => await _collection
            .Find(_ => true)
            .SortByDescending(a => a.TimestampUtc)
            .Limit(limit)
            .ToListAsync(cancellationToken);
}
