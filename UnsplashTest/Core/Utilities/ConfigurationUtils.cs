using Microsoft.Extensions.Configuration;

namespace UnsplashTest.Core.Utilities;

public static class ConfigurationUtils
{

    private static IConfiguration? _configuration;

    public static IConfiguration InitConfiguration(string path)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(path, optional: true, reloadOnChange: true)
            .Build();
        _configuration = config;
        return config;
    }

    // This method retrieves a configuration value by its key from the provided IConfiguration object.
    public static string GetConfigurationByKey(string key, IConfiguration? config = null)
    {
        if (config == null && _configuration == null)
        {
            throw new InvalidOperationException("Configuration has not been initialized.");
        }

        var value = config == null ? _configuration![key] : config[key];

        if (!string.IsNullOrEmpty(value)) return value;

        var message = $"Attribute [{key}] has not been set in AppSettings";
        throw new InvalidDataException(message);

    }
}