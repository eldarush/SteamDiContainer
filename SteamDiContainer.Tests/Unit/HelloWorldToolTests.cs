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
    public void Constructor_ValidLogger_CreatesInstance()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act
        var tool = new HelloWorldTool(logger);
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("HelloWorldTool"));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new HelloWorldTool(null!));
        Assert.That(exception.ParamName, Is.EqualTo("logger"));
    }

    [Test]
    public void Name_GetProperty_ReturnsCorrectValue()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new HelloWorldTool(logger);
        
        // Act
        var name = tool.Name;
        
        // Assert
        Assert.That(name, Is.EqualTo("HelloWorldTool"));
    }

    [Test]
    public void Execute_ValidInput_DoesNotThrowException()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new HelloWorldTool(logger);
        
        // Act & Assert
        Assert.That(() => tool.Execute(), Throws.Nothing);
    }

    [Test]
    public void Tool_Instance_ImplementsIToolInterface()
    {
        // Arrange
        var logger = new ConsoleLogger();
        var tool = new HelloWorldTool(logger);
        
        // Act & Assert
        Assert.That(tool, Is.InstanceOf<ITool>());
    }

    [Test]
    public void Tool_ContainerResolution_ResolvesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        
        // Act
        var tool = container.Resolve<HelloWorldTool>();
        
        // Assert
        Assert.That(tool, Is.Not.Null);
        Assert.That(tool.Name, Is.EqualTo("HelloWorldTool"));
    }
}