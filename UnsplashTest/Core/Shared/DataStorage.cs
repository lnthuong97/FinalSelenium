using System.Collections.Concurrent;

namespace UnsplashTest.Core.Shared;

public class DataStorage
{
    private static readonly Lazy<DataStorage> _instance = new(() => new DataStorage());
    private readonly ConcurrentDictionary<string, object> _storage = new();

    private DataStorage() { }
    public static DataStorage Instance => _instance.Value;
    public void Set<T>(string key, T value)
    {
        ArgumentNullException.ThrowIfNull(key);
        _storage[key] = value!;
    }
    public T Get<T>(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        
        if (!_storage.TryGetValue(key, out var value))
        {
            throw new KeyNotFoundException($"Key '{key}' not found in DataStorage");
        }

        return (T)value;
    }
    public bool TryGet<T>(string key, out T? value)
    {
        if (key == null || !_storage.TryGetValue(key, out var storedValue))
        {
            value = default;
            return false;
        }

        try
        {
            value = (T)storedValue;
            return true;
        }
        catch
        {
            value = default;
            return false;
        }
    }
    public T GetOrDefault<T>(string key, T defaultValue = default!)
    {
        return TryGet<T>(key, out var value) ? value! : defaultValue;
    }
    public bool ContainsKey(string key)
    {
        return key != null && _storage.ContainsKey(key);
    }
    public bool Remove(string key)
    {
        return key != null && _storage.TryRemove(key, out _);
    }
    public void Clear()
    {
        _storage.Clear();
    }
    public int Count => _storage.Count;
    public IEnumerable<string> Keys => _storage.Keys;
}
