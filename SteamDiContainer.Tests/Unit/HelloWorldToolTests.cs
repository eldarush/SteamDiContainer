using NUnit.Framework;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.DependencyInjection;
using System.IO;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Unit tests for HelloWorldTool
/// </summary>
[TestFixture]
public class HelloWorldToolTests
{
    [Test]
    public void Constructor_WithValidLogger_ShouldCreateInstance()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act
        var tool = new HelloWorldTool(logger);
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("HelloWorldTool", tool.Name);
    }

    [Test]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new HelloWorldTool(null!));
        Assert.AreEqual("logger", exception.ParamName);
    }

    [Test]
    public void Name_ShouldReturnCorrectValue()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new HelloWorldTool(logger);
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.AreEqual("HelloWorldTool", name);
    }

    [Test]
    public void Execute_ShouldNotThrowException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new HelloWorldTool(logger);
        
        // Act & Assert
        Assert.DoesNotThrow(() => tool.Execute());
    }

    [Test]
    public void Tool_ShouldImplementIToolInterface()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new HelloWorldTool(logger);
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ShouldBeResolvableFromContainer()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        
        // Act
        var tool = container.Resolve<HelloWorldTool>();
        
        // Assert
        Assert.NotNull(tool);
        Assert.AreEqual("HelloWorldTool", tool.Name);
    }
}