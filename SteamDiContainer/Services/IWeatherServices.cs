namespace SteamDiContainer.Services;

/// <summary>
/// Interface for weather data retrieval services
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Gets current weather data for a specified city
    /// </summary>
    /// <param name="cityName">Name of the city</param>
    /// <param name="cancellationToken">Cancellation token for async operation</param>
    /// <returns>Weather information for the city</returns>
    Task<WeatherInfo> GetCurrentWeatherAsync(string cityName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates if a city name is valid for weather lookup
    /// </summary>
    /// <param name="cityName">City name to validate</param>
    /// <returns>True if valid, false otherwise</returns>
    bool IsValidCityName(string cityName);
}

/// <summary>
/// Interface for HTTP client abstraction to support testing
/// </summary>
public interface IHttpClientWrapper
{
    /// <summary>
    /// Performs an HTTP GET request
    /// </summary>
    /// <param name="requestUri">The URI to request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>HTTP response as string</returns>
    Task<string> GetStringAsync(string requestUri, CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents weather information for a location
/// </summary>
public class WeatherInfo
{
    public string City { get; set; } = string.Empty;
    
    public string Country { get; set; } = string.Empty;
    
    public double Temperature { get; set; }
    
    public string Condition { get; set; } = string.Empty;
    
    public int Humidity { get; set; }
    
    public double WindSpeed { get; set; }
    
    public double Pressure { get; set; }
    
    public DateTime Timestamp { get; set; }
    
    public bool IsRealData { get; set; }
}