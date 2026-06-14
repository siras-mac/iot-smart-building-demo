using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace SmartBuilding.Infrastructure.Persistence;

/// <summary>Holds the MongoDB database handle, created once from configuration.</summary>
public class MongoContext
{
    public IMongoDatabase Database { get; }

    public MongoContext(IOptions<MongoSettings> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        Database = client.GetDatabase(options.Value.Database);
    }
}
