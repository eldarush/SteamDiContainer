using NUnit.Framework;
using SteamDiContainer.Services;
using SteamDiContainer.DependencyInjection;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Unit tests for Logger services
/// </summary>
[TestFixture]
public class LoggerServiceTests
{
    [Test]
    public void ConsoleLogger_Instance_ImplementsILogger()
    {
        // Arrange & Act
        var logger = new ConsoleLogger();
        
        // Assert
        Assert.That(logger, Is.InstanceOf<ILogger>());
    }

    [Test]
    public void ConsoleLogger_LogMethods_DoNotThrowExceptions()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act & Assert
        Assert.That(() => logger.Log("Test log message"), Throws.Nothing);
        Assert.That(() => logger.LogInfo("Test info message"), Throws.Nothing);
        Assert.That(() => logger.LogError("Test error message"), Throws.Nothing);
        Assert.That(() => logger.LogWarning("Test warning message"), Throws.Nothing);
    }

    [Test]
    public void ConsoleLogger_ContainerResolution_ResolvesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        
        // Act
        var logger = container.Resolve<ILogger>();
        
        // Assert
        Assert.That(logger, Is.Not.Null);
        Assert.That(logger, Is.InstanceOf<ConsoleLogger>());
    }

    [Test]
    public void ConsoleLogger_SingletonLifetime_ReturnsSameInstance()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        
        // Act
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        
        // Assert
        Assert.That(logger1, Is.SameAs(logger2));
    }

    [Test]
    public void ConsoleLogger_TransientLifetime_ReturnsDifferentInstances()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Transient);
        
        // Act
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        
        // Assert
        Assert.That(logger1, Is.Not.SameAs(logger2));
    }
}