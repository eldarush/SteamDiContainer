using System.Text.Json;
using SteamDiContainer.Services;

public class WeatherApiComService : IWeatherService
{
    private readonly IHttpClientWrapper _httpClient;
    private readonly ILogger _logger;
    private readonly string _apiKey = "48d166038b59489c807174927252408"; // Hopefully this key still works lmao i ain't paying for an api

    public WeatherApiComService(IHttpClientWrapper httpClient, ILogger logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<WeatherInfo> GetCurrentWeatherAsync(string cityName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(cityName))
            throw new ArgumentException("City name cannot be empty.", nameof(cityName));

        var url = $"http://api.weatherapi.com/v1/current.json?key={_apiKey}&q={Uri.EscapeDataString(cityName)}";
        try
        {
            var response = await _httpClient.GetStringAsync(url, cancellationToken);
            using var doc = JsonDocument.Parse(response);
            var root = doc.RootElement;
            var location = root.GetProperty("location");
            var current = root.GetProperty("current");

            return new WeatherInfo
            {
                City = location.GetProperty("name").GetString() ?? cityName,
                Country = location.GetProperty("country").GetString() ?? "Unknown",
                Temperature = current.GetProperty("temp_c").GetDouble(),
                Condition = current.GetProperty("condition").GetProperty("text").GetString() ?? "Unknown",
                Humidity = current.GetProperty("humidity").GetInt32(),
                WindSpeed = current.GetProperty("wind_kph").GetDouble(),
                Pressure = current.GetProperty("pressure_mb").GetDouble(),
                Timestamp = DateTime.Now,
                IsRealData = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"WeatherAPI.com call failed: {ex.Message}. Returning fallback data.");
            return new WeatherInfo
            {
                City = cityName,
                Country = "Unknown",
                Temperature = 0,
                Condition = "Unavailable",
                Humidity = 0,
                WindSpeed = 0,
                Pressure = 0,
                Timestamp = DateTime.Now,
                IsRealData = false
            };
        }
    }

    public bool IsValidCityName(string cityName)
        => !string.IsNullOrWhiteSpace(cityName) && cityName.Trim().Length >= 2;
}
