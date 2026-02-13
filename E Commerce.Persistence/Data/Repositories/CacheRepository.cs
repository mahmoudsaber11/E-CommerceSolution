using E_Commerce.Domain.Contracts;
using StackExchange.Redis;
namespace E_Commerce.Persistence.Data.Repositories;

public class CacheRepository : ICacheRepository
{
    private readonly IDatabase _database;

    public CacheRepository(IConnectionMultiplexer connection)
    {
        _database = connection.GetDatabase();
    }
    public async Task<string?> GetAsync(string cacheKey)
    {
        var cacheValue =await _database.StringGetAsync(cacheKey);
        if (cacheValue.IsNullOrEmpty) return null;
        return cacheValue.ToString();
    }

    public async Task SetAsync(string cacheKey, string cacheValue, TimeSpan TimeToLive)
    {
        await _database.StringSetAsync(cacheKey, cacheValue, TimeToLive);
    }
}
