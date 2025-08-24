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
    public void ConsoleLogger_ShouldImplementILogger()
    {
        // Arrange & Act
        var logger = new ConsoleLogger();
        
        // Assert
        Assert.That(logger, Is.InstanceOf<ILogger>());
    }

    [Test]
    public void ConsoleLogger_LogMethods_ShouldNotThrowExceptions()
    {
        // Arrange
        var logger = new ConsoleLogger();
        
        // Act & Assert
        Assert.DoesNotThrow(() => logger.Log("Test log message"));
        Assert.DoesNotThrow(() => logger.LogInfo("Test info message"));
        Assert.DoesNotThrow(() => logger.LogError("Test error message"));
        Assert.DoesNotThrow(() => logger.LogWarning("Test warning message"));
    }

    [Test]
    public void ConsoleLogger_ShouldBeResolvableFromContainer()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        
        // Act
        var logger = container.Resolve<ILogger>();
        
        // Assert
        Assert.NotNull(logger);
        Assert.IsInstanceOf<ConsoleLogger>(logger);
    }

    [Test]
    public void ConsoleLogger_Singleton_ShouldReturnSameInstance()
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
    public void ConsoleLogger_Transient_ShouldReturnDifferentInstances()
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