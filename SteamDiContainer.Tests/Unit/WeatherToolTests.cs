using NUnit.Framework;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.DependencyInjection;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Unit tests for WeatherTool
/// </summary>
[TestFixture]
public class WeatherToolTests
{
    private static WeatherTool CreateWeatherTool()
    {
        var logger = new ConsoleLogger();
        var httpClient = new HttpClientWrapper(logger);
        var weatherService = new OpenWeatherMapService(httpClient, logger);
        
        return new WeatherTool(logger, weatherService);
    }
    
    private static Container CreateConfiguredContainer()
    {
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<IHttpClientWrapper, HttpClientWrapper>(ServiceLifetime.Singleton);
        container.Register<IWeatherService, OpenWeatherMapService>(ServiceLifetime.Singleton);
        container.Register<WeatherTool>(ServiceLifetime.Transient);
        return container;
    }

    [Test]
    public void Constructor_WithValidDependencies_ShouldCreateInstance()
    {
        // Act
        var tool = CreateWeatherTool();
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("WeatherTool", tool.Name);
    }

    [Test]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var httpClient = new HttpClientWrapper(logger);
        var weatherService = new OpenWeatherMapService(httpClient, logger);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new WeatherTool(null!, weatherService));
        Assert.AreEqual("logger", exception.ParamName);
    }

    [Test]
    public void Constructor_WithNullWeatherService_ShouldThrowArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new WeatherTool(logger, null!));
        Assert.AreEqual("weatherService", exception.ParamName);
    }

    [Test]
    public void Name_ShouldReturnCorrectValue()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.AreEqual("WeatherTool", name);
    }

    [Test]
    public void Execute_WithKnownCity_ShouldNotThrowException()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Redirect input for testing with known city and exit
        var input = "London\nexit\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.DoesNotThrow(() => tool.Execute());
    }

    [Test]
    public void Execute_WithUnknownCity_ShouldNotThrowException()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Redirect input for testing with unknown city and exit
        var input = "UnknownCityName\nexit\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.DoesNotThrow(() => tool.Execute());
    }

    [Test]
    public void Execute_WithExitInput_ShouldNotThrowException()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Redirect input for testing with exit input
        var input = "exit\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.DoesNotThrow(() => tool.Execute());
    }

    [Test]
    public void Tool_ShouldImplementIToolInterface()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ShouldBeResolvableFromContainer()
    {
        // Arrange
        var container = CreateConfiguredContainer();
        
        // Act
        var tool = container.Resolve<WeatherTool>();
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("WeatherTool", tool.Name);
    }
}