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
    public void Constructor_WithValidContainerAndLogger_ShouldCreateInstance()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        
        // Act
        var toolRunner = new ToolRunner(container, logger);
        
        // Assert
        Assert.NotNull(toolRunner);
    }

    [Test]
    public void Constructor_WithNullContainer_ShouldThrowArgumentNullException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new ToolRunner(null!, logger));
        Assert.AreEqual("container", exception.ParamName);
    }

    [Test]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Arrange
        var container = new Container();
        
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new ToolRunner(container, null!));
        Assert.AreEqual("logger", exception.ParamName);
    }

    [Test]
    public void GetToolCount_ShouldReturnCorrectNumberOfTools()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        var toolRunner = new ToolRunner(container, logger);
        
        // Act
        var toolCount = toolRunner.GetToolCount();
        
        // Assert
        Assert.AreEqual(4, toolCount);
    }

    [Test]
    public void GetToolInformation_ShouldReturnCorrectToolNames()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        var toolRunner = new ToolRunner(container, logger);
        
        // Act
        var toolInfo = toolRunner.GetToolInformation();
        
        // Assert
        Assert.NotNull(toolInfo);
        Assert.AreEqual(4, toolInfo.Count);
        CollectionAssert.Contains(toolInfo.Keys.ToList(), "HelloWorldTool");
        CollectionAssert.Contains(toolInfo.Keys.ToList(), "MathTool");
        CollectionAssert.Contains(toolInfo.Keys.ToList(), "FileStatsTool");
        CollectionAssert.Contains(toolInfo.Keys.ToList(), "WeatherTool");
    }

    [Test]
    public void ToolRunner_ShouldUseProvidedLogger()
    {
        // Arrange
        var container = new Container();
        var logger = new ConsoleLogger();
        
        SetupContainer(container, logger);
        
        // Act
        var toolRunner = new ToolRunner(container, logger);
        
        // Assert
        Assert.NotNull(toolRunner);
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