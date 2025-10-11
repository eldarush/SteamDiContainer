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
        var weatherService = new WeatherApiComService(httpClient, logger);
        
        return new WeatherTool(logger, weatherService);
    }
    
    private static Container CreateConfiguredContainer()
    {
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<IHttpClientWrapper, HttpClientWrapper>(ServiceLifetime.Singleton);
        container.Register<IWeatherService, WeatherApiComService>(ServiceLifetime.Singleton);
        container.Register<WeatherTool>(ServiceLifetime.Transient);
        return container;
    }

    [Test]
    public void Constructor_ValidDependencies_CreatesInstance()
    {
        // Act
        var tool = CreateWeatherTool();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("WeatherTool"));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var httpClient = new HttpClientWrapper(logger);
        var weatherService = new WeatherApiComService(httpClient, logger);
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new WeatherTool(null!, weatherService));
        Assert.That(exception.ParamName, Is.EqualTo("logger"));
    }

    [Test]
    public void Constructor_NullWeatherService_ThrowsArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => 
            new WeatherTool(logger, null!));
        Assert.That(exception.ParamName, Is.EqualTo("weatherService"));
    }

    [Test]
    public void Name_GetProperty_ReturnsCorrectValue()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.That(name, Is.EqualTo("WeatherTool"));
    }

    [Test]
    public void Execute_KnownCity_DoesNotThrowException()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Redirect input for testing with known city and exit
        var input = "London\nexit\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.That(() => tool.Execute(), Throws.Nothing);
    }

    [Test]
    public void Execute_UnknownCity_DoesNotThrowException()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Redirect input for testing with unknown city and exit
        var input = "UnknownCityName\nexit\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.That(() => tool.Execute(), Throws.Nothing);
    }

    [Test]
    public void Execute_ExitInput_DoesNotThrowException()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Redirect input for testing with exit input
        var input = "exit\n";
        var inputReader = new StringReader(input);
        Console.SetIn(inputReader);
        
        // Act & Assert
        Assert.That(() => tool.Execute(), Throws.Nothing);
    }

    [Test]
    public void Tool_Instance_ImplementsIToolInterface()
    {
        // Arrange
        var tool = CreateWeatherTool();
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ContainerResolution_ResolvesCorrectly()
    {
        // Arrange
        var container = CreateConfiguredContainer();
        
        // Act
        var tool = container.Resolve<WeatherTool>();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("WeatherTool"));
    }
}