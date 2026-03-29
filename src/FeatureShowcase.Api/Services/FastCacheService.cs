using System.Collections.Concurrent;

namespace FeatureShowcase.Api;

// NEW WAY: ValueTask<T> avoids allocating a Task on the synchronous cache-hit path.
// Compare with OldFastCacheService.cs which uses Task<T> everywhere.
public sealed class FastCacheService
{
    private readonly ConcurrentDictionary<string, string> _cache = new();

    // ValueTask<T> is useful when a method often completes synchronously
    // (e.g., cache hit) but sometimes needs to do real async work.
    public ValueTask<string> GetOrComputeAsync(string key)
    {
        if (_cache.TryGetValue(key, out var cached))
        {
            // Sync fast path: no allocation of a Task.
            return ValueTask.FromResult(cached);
        }

        return new ValueTask<string>(ComputeAndStoreAsync(key));
    }

    private async Task<string> ComputeAndStoreAsync(string key)
    {
        await Task.Delay(50);
        var value = $"computed:{key}:{Guid.NewGuid():N}";
        _cache[key] = value;
        return value;
    }
}

// OLD WAY: Before ValueTask, you'd return Task<T> everywhere.
// Cache hits still allocate a Task object via Task.FromResult.
public sealed class OldFastCacheService
{
    private readonly ConcurrentDictionary<string, string> _cache = new();

    public Task<string> GetOrComputeAsync(string key)
    {
        if (_cache.TryGetValue(key, out var cached))
        {
            // Allocates a Task<string> even for the synchronous cache-hit path.
            return Task.FromResult(cached);
        }

        return ComputeAndStoreAsync(key);
    }

    private async Task<string> ComputeAndStoreAsync(string key)
    {
        await Task.Delay(50);
        var value = $"computed:{key}:{Guid.NewGuid():N}";
        _cache[key] = value;
        return value;
    }
}
