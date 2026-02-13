using E_Commerce.Domain.Contracts;
using E_Commerce.Services_Abstraction.Interfaces;
using System.Text.Json;

namespace E_Commerce.Services.Classes;

public class CacheService : ICacheService
{
    private readonly ICacheRepository _cacheRepository;

    public CacheService(ICacheRepository cacheRepository)
    {
        _cacheRepository = cacheRepository;
    }
    public Task<string?> GetAsync(string cacheKey)
    {
        return _cacheRepository.GetAsync(cacheKey);
    }

    public async Task SetAsync(string cacheKey, object cacheValue, TimeSpan TimeToLive)
    {
        var value = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        await _cacheRepository.SetAsync(cacheKey, value, TimeToLive);
    }
}
