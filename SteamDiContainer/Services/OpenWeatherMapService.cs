using System.Text.Json;

namespace SteamDiContainer.Services;

/// <summary>
/// OpenWeatherMap API service with fallback to mock data
/// </summary>
public class OpenWeatherMapService : IWeatherService
{
    private readonly IHttpClientWrapper _httpClient;
    private readonly ILogger _logger;
    private readonly string _apiKey = "demo_key"; // Use demo key, fallback to mock
    private readonly Dictionary<string, WeatherInfo> _mockData;

    public OpenWeatherMapService(IHttpClientWrapper httpClient, ILogger logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mockData = InitializeMockData();
    }

    public async Task<WeatherInfo> GetCurrentWeatherAsync(string cityName, CancellationToken cancellationToken = default)
    {
        if (!IsValidCityName(cityName))
        {
            throw new ArgumentException($"Invalid city name: {cityName}", nameof(cityName));
        }

        try
        {
            return await GetRealWeatherDataAsync(cityName, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"API call failed: {ex.Message}. Using mock data.");
            return GetMockWeatherData(cityName);
        }
    }

    public bool IsValidCityName(string cityName)
    {
        return !string.IsNullOrWhiteSpace(cityName) && cityName.Trim().Length >= 2;
    }

    private async Task<WeatherInfo> GetRealWeatherDataAsync(string cityName, CancellationToken cancellationToken)
    {
        var url = $"http://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(cityName)}&appid={_apiKey}&units=metric";
        
        var response = await _httpClient.GetStringAsync(url, cancellationToken);
        
        using var doc = JsonDocument.Parse(response);
        var root = doc.RootElement;

        return new WeatherInfo
        {
            City = root.GetProperty("name").GetString() ?? cityName,
            Country = root.GetProperty("sys").GetProperty("country").GetString() ?? "Unknown",
            Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
            Condition = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "Unknown",
            Humidity = root.GetProperty("main").GetProperty("humidity").GetInt32(),
            WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDouble() * 3.6, // m/s to km/h
            Pressure = root.GetProperty("main").GetProperty("pressure").GetDouble(),
            Timestamp = DateTime.Now,
            IsRealData = true
        };
    }

    private WeatherInfo GetMockWeatherData(string cityName)
    {
        if (_mockData.TryGetValue(cityName.ToLowerInvariant(), out var data))
        {
            return CreateVariedMockData(data);
        }

        return CreateRandomMockData(cityName);
    }

    private static WeatherInfo CreateVariedMockData(WeatherInfo baseData)
    {
        var random = new Random();
        return new WeatherInfo
        {
            City = baseData.City,
            Country = baseData.Country,
            Temperature = baseData.Temperature + random.Next(-5, 6),
            Condition = baseData.Condition,
            Humidity = Math.Clamp(baseData.Humidity + random.Next(-10, 11), 0, 100),
            WindSpeed = Math.Max(0, baseData.WindSpeed + random.Next(-5, 6)),
            Pressure = baseData.Pressure + random.Next(-10, 11),
            Timestamp = DateTime.Now,
            IsRealData = false
        };
    }

    private static WeatherInfo CreateRandomMockData(string cityName)
    {
        var random = new Random();
        var conditions = new[] { "Clear", "Cloudy", "Rainy", "Sunny", "Overcast" };

        return new WeatherInfo
        {
            City = cityName,
            Country = "Unknown",
            Temperature = random.Next(-10, 40),
            Condition = conditions[random.Next(conditions.Length)],
            Humidity = random.Next(20, 90),
            WindSpeed = random.Next(0, 25),
            Pressure = random.Next(980, 1040),
            Timestamp = DateTime.Now,
            IsRealData = false
        };
    }

    private static Dictionary<string, WeatherInfo> InitializeMockData()
    {
        return new Dictionary<string, WeatherInfo>(StringComparer.OrdinalIgnoreCase)
        {
            ["london"] = new() { City = "London", Country = "GB", Temperature = 15, Condition = "Cloudy", Humidity = 65, WindSpeed = 12, Pressure = 1013 },
            ["paris"] = new() { City = "Paris", Country = "FR", Temperature = 18, Condition = "Clear", Humidity = 55, WindSpeed = 8, Pressure = 1018 },
            ["tokyo"] = new() { City = "Tokyo", Country = "JP", Temperature = 22, Condition = "Sunny", Humidity = 70, WindSpeed = 6, Pressure = 1015 },
            ["new york"] = new() { City = "New York", Country = "US", Temperature = 20, Condition = "Partly Cloudy", Humidity = 60, WindSpeed = 10, Pressure = 1012 }
        };
    }
}