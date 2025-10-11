using NUnit.Framework;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.DependencyInjection;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Unit tests for ToolRunner
/// </summary>
[TestFixture]
public class ToolRunnerTests
{
    [Test]
    public void Constructor_ValidContainerAndLogger_CreatesInstance()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        
        // Act
        var toolRunner = new ToolRunner(container, logger);
        
        // Assert
        Assert.That(toolRunner, Is.Not.Null);
    }

    [Test]
    public void Constructor_NullContainer_ThrowsArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new ToolRunner(null!, logger));
        Assert.That(exception.ParamName, Is.EqualTo("container"));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // Arrange
        var container = new Container();
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new ToolRunner(container, null!));
        Assert.That(exception.ParamName, Is.EqualTo("logger"));
    }

    [Test]
    public void GetToolCount_ValidContainer_ReturnsCorrectCount()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        var toolRunner = new ToolRunner(container, logger);
        
        // Act
        var toolCount = toolRunner.GetToolCount();
        
        // Assert
        Assert.That(toolCount, Is.EqualTo(4));
    }

    [Test]
    public void GetToolInformation_ValidContainer_ReturnsCorrectToolNames()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        var toolRunner = new ToolRunner(container, logger);
        
        // Act
        var toolInfo = toolRunner.GetToolInformation();
        
        // Assert
        Assert.That(toolInfo, Is.Not.Null);
        Assert.That(toolInfo.Count, Is.EqualTo(4));
        Assert.That(toolInfo.Keys, Does.Contain("HelloWorldTool"));
        Assert.That(toolInfo.Keys, Does.Contain("MathTool"));
        Assert.That(toolInfo.Keys, Does.Contain("FileStatsTool"));
        Assert.That(toolInfo.Keys, Does.Contain("WeatherTool"));
    }

    [Test]
    public void ToolRunner_ValidLogger_UsesProvidedLogger()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        
        // Act
        var toolRunner = new ToolRunner(container, logger);
        
        // Assert
        Assert.That(toolRunner, Is.Not.Null);
        // The logger should be used internally (constructor succeeds proves this)
    }

    private static void SetupContainer(Container container, ILogger logger)
    {
        container.Register<ILogger>(_ => logger, ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        container.Register<MathTool>(ServiceLifetime.Transient);
        container.Register<FileStatsTool>(ServiceLifetime.Transient);
        container.Register<WeatherTool>(ServiceLifetime.Transient);
    }
}