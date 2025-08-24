using SteamDiContainer.Services;

namespace SteamDiContainer.Tools;

/// <summary>
/// Enhanced weather tool with real API integration and fallback
/// Demonstrates Dependency Injection and SOLID principles
/// </summary>
public class WeatherTool : ITool
{
    private readonly ILogger _logger;
    private readonly IWeatherService _weatherService;

    /// <summary>
    /// Initializes a new instance of WeatherTool with dependencies
    /// </summary>
    /// <param name="logger">Logger service</param>
    /// <param name="weatherService">Weather data service</param>
    public WeatherTool(ILogger logger, IWeatherService weatherService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
    }

    /// <summary>
    /// Gets the name of the tool
    /// </summary>
    public string Name => "WeatherTool";

    /// <summary>
    /// Executes the weather tool with enhanced functionality
    /// </summary>
    public void Execute()
    {
        _logger.LogInfo($"[Lazy Init] Creating {Name}...");
        _logger.Log("Executing Enhanced WeatherTool...");

        try
        {
            DisplayWelcomeMessage();
            
            bool continueFetching = true;
            while (continueFetching)
            {
                var cityName = GetCityInput();
                
                if (string.IsNullOrEmpty(cityName))
                {
                    break;
                }

                var weatherTask = FetchWeatherAsync(cityName);
                var weather = weatherTask.Result; // Simplified for console app
                
                DisplayWeatherInfo(weather);
                
                continueFetching = PromptForContinuation();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during weather tool execution: {ex.Message}");
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        _logger.Log("Enhanced WeatherTool execution completed.");
    }

    /// <summary>
    /// Displays welcome message and usage information
    /// </summary>
    private static void DisplayWelcomeMessage()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Enhanced Weather Information Tool ===");
        Console.ResetColor();
        Console.WriteLine("Features:");
        Console.WriteLine("• Real-time weather data from WeatherAPI.com");
        Console.WriteLine("• Automatic fallback to mock data if API unavailable");
        Console.WriteLine("• Support for cities worldwide");
        Console.WriteLine();
    }

    /// <summary>
    /// Gets city input from user with validation
    /// </summary>
    private string? GetCityInput()
    {
        Console.Write("Enter city name (or 'exit' to quit): ");
        var input = Console.ReadLine()?.Trim();
        
        if (string.IsNullOrEmpty(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (!_weatherService.IsValidCityName(input))
        {
            Console.WriteLine("Invalid city name. Please enter at least 2 characters.");
            return GetCityInput();
        }

        return input;
    }

    /// <summary>
    /// Fetches weather data asynchronously
    /// </summary>
    private async Task<WeatherInfo> FetchWeatherAsync(string cityName)
    {
        Console.WriteLine("Fetching weather data...");
        
        try
        {
            return await _weatherService.GetCurrentWeatherAsync(cityName);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to fetch weather for {cityName}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Displays weather information in a formatted way
    /// </summary>
    private void DisplayWeatherInfo(WeatherInfo weather)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== WEATHER REPORT ===");
        Console.ResetColor();

        Console.WriteLine($"📍 Location: {weather.City}, {weather.Country}");
        Console.WriteLine($"🌡️  Temperature: {FormatTemperature(weather.Temperature)}");
        Console.WriteLine($"☁️  Condition: {weather.Condition}");
        Console.WriteLine($"💧 Humidity: {weather.Humidity}%");
        Console.WriteLine($"💨 Wind Speed: {weather.WindSpeed:F1} km/h");
        Console.WriteLine($"📊 Pressure: {weather.Pressure:F0} hPa");
        Console.WriteLine($"🕐 Updated: {weather.Timestamp:HH:mm:ss}");
        
        // Indicate data source
        Console.ForegroundColor = weather.IsRealData ? ConsoleColor.Green : ConsoleColor.Yellow;
        Console.WriteLine($"📡 Data Source: {(weather.IsRealData ? "Live API" : "Mock Data")}");
        Console.ResetColor();
        Console.WriteLine();
        
        _logger.Log($"Weather displayed for {weather.City}: {weather.Temperature}°C, {weather.Condition}");
    }

    /// <summary>
    /// Formats temperature with color coding
    /// </summary>
    private static string FormatTemperature(double temperature)
    {
        var originalColor = Console.ForegroundColor;
        
        Console.ForegroundColor = temperature switch
        {
            < 0 => ConsoleColor.Blue,
            < 15 => ConsoleColor.Cyan,
            < 25 => ConsoleColor.Green,
            < 35 => ConsoleColor.Yellow,
            _ => ConsoleColor.Red
        };
        
        var result = $"{temperature:F1}°C";
        Console.ForegroundColor = originalColor;
        
        return result;
    }

    /// <summary>
    /// Prompts user to continue with more weather lookups
    /// </summary>
    private static bool PromptForContinuation()
    {
        Console.Write("Check weather for another city? (y/n): ");
        var response = Console.ReadLine()?.Trim().ToLowerInvariant();
        return response == "y" || response == "yes";
    }
}