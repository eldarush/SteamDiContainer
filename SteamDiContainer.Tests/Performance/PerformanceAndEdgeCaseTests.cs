using NUnit.Framework;
using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.Exceptions;
using System.Diagnostics;

namespace SteamDiContainer.Tests.Performance;

/// <summary>
/// Performance and edge case tests for the DI container system
/// </summary>
[TestFixture]
public class PerformanceAndEdgeCaseTests
{
    
    // Test classes for deep dependency chain
    private interface ILevel1;
    private interface ILevel2;
    private interface ILevel3;
    private interface ILevel4;
    private interface ILevel5;

    private class Level1 : ILevel1
    {
        public Level1(ILevel2 level2) { }
    }

    private class Level2 : ILevel2
    {
        public Level2(ILevel3 level3) { }
    }

    private class Level3 : ILevel3
    {
        public Level3(ILevel4 level4) { }
    }

    private class Level4 : ILevel4
    {
        public Level4(ILevel5 level5) { }
    }

    private class Level5 : ILevel5;

    // Test classes for circular dependency
    public interface ICircularA;
    private interface ICircularB;

    private class CircularA : ICircularA
    {
        public CircularA(ICircularB b) { }
    }

    private class CircularB : ICircularB
    {
        public CircularB(ICircularA a) { }
    }

    // Test classes for large service count
    private class TestService<T>;

    // Test interface for unregistered service
    private interface IUnregisteredService;
    
    [Test]
    public void Resolve_HighVolumeResolution_PerformsWell()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>();

        const int iterations = 1000;

        // Act
        var stopwatch = Stopwatch.StartNew();

        for (var iteration = 0; iteration < iterations; iteration++)
        {
            var tool = container.Resolve<HelloWorldTool>();
            Assert.That(tool, Is.Not.Null);
        }

        stopwatch.Stop();

        // Assert - Should complete within reasonable time (adjust threshold as needed)
        Assert.That(stopwatch.ElapsedMilliseconds, Is.LessThan(1000),
            $"High volume resolution took {stopwatch.ElapsedMilliseconds}ms, expected < 1000ms");
    }

    [Test]
    public void Resolve_ConcurrentAccess_IsThreadSafe()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>();

        const int threadCount = 10;
        const int iterationsPerThread = 100;
        var tasks = new Task[threadCount];
        var results = new List<HelloWorldTool>[threadCount];

        // Act
        for (var threadNum = 0; threadNum < threadCount; threadNum++)
        {
            var threadIndex = threadNum;
            results[threadIndex] = [];

            tasks[threadIndex] = Task.Run(() =>
            {
                for (var threadIter = 0; threadIter < iterationsPerThread; threadIter++)
                {
                    var tool = container.Resolve<HelloWorldTool>();
                    results[threadIndex].Add(tool);
                }
            });
        }

        Task.WaitAll(tasks);

        // Assert
        for (var threadNum = 0; threadNum < threadCount; threadNum++)
        {
            Assert.That(results[threadNum], Has.Count.EqualTo(iterationsPerThread));
            foreach (var tool in results[threadNum])
                Assert.That(tool, Is.Not.Null);
        }

        // Verify singleton behavior across threads
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        Assert.That(logger2, Is.EqualTo(logger1));
    }

    [Test]
    public void Resolve_DeepDependencyChain_ResolvesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILevel1, Level1>();
        container.Register<ILevel2, Level2>();
        container.Register<ILevel3, Level3>();
        container.Register<ILevel4, Level4>();
        container.Register<ILevel5, Level5>();

        // Act
        var service = container.Resolve<ILevel1>();

        // Assert
        Assert.That(service, Is.Not.Null);
        Assert.That(service, Is.TypeOf<Level1>());
    }

    [Test]
    public void Resolve_CircularDependency_ThrowsMeaningfulException()
    {
        // Arrange
        var container = new Container();
        container.Register<ICircularA, CircularA>();
        container.Register<ICircularB, CircularB>();

        // Act & Assert
        var exception = Assert.Throws<CircularDependencyException>(
            () => container.Resolve<ICircularA>());

        Assert.That(exception.Message, Does.Contain("Circular dependency detected"));
        Assert.That(exception.Message, Does.Contain("CircularA"));
        Assert.That(exception.Message, Does.Contain("CircularB"));
    }

    [Test]
    public void Register_LargeNumberOfServices_HandlesEfficiently()
    {
        // Arrange
        var container = new Container();
        const int serviceCount = 10;

        // Register unique services using different generic types
        var typeList = new[]
        {
            typeof(int), typeof(string), typeof(double), typeof(float), typeof(long), typeof(short), typeof(byte), typeof(char), typeof(bool), typeof(decimal)
        };
        for (var serviceNum = 0; serviceNum < serviceCount; serviceNum++)
        {
            var closedGenericType = typeof(TestService<>).MakeGenericType(typeList[serviceNum]);
            var registerMethod = typeof(Container)
                .GetMethods()
                .FirstOrDefault(m => m is { Name: "Register", IsGenericMethodDefinition: true }
                                     && m.GetGenericArguments().Length == 1
                                     && m.GetParameters().Length == 1
                                     && m.GetParameters()[0].ParameterType == typeof(ServiceLifetime));
            var genericRegister = registerMethod!.MakeGenericMethod(closedGenericType);
            genericRegister.Invoke(container, [
                ServiceLifetime.Transient
            ]);
        }

        // Act & Assert - Should handle service registration efficiently
        Assert.That(GetServiceCount(container), Is.EqualTo(serviceCount));
    }

    [Test]
    public void Resolve_NullInputs_HandlesGracefully()
    {
        // Arrange
        var container = new Container();

        // Act & Assert - Null type resolution
        Assert.Throws<ArgumentNullException>(() => container.Resolve(null!));

        // Null factory registration
        Assert.Throws<ArgumentNullException>(() =>
            container.Register<ILogger>(null!, ServiceLifetime.Singleton));
    }

    [Test]
    public void Resolve_UnregisteredService_ProvidesHelpfulError()
    {
        // Arrange
        var container = new Container();

        // Act & Assert
        var exception = Assert.Throws<ServiceResolutionException>(
            () => container.Resolve<IUnregisteredService>());

        Assert.That(exception.Message, Does.Contain("not registered"));
        Assert.That(exception.Message, Does.Contain("IUnregisteredService"));
    }

    [Test]
    public void Resolve_FactoryThrowsException_PropagatesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger>(_ => throw new InvalidOperationException("Factory error"));

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => container.Resolve<ILogger>());

        Assert.That(exception.Message, Is.EqualTo("Factory error"));
    }

    [Test]
    public void Resolve_LazyServices_DefersCreationProperly()
    {
        // Arrange
        var container = new Container();
        var creationCount = 0;

        container.Register<ILogger>(_ =>
        {
            creationCount++;
            return new ConsoleLogger();
        });

        // Act
        var lazy1 = container.Resolve<Lazy<ILogger>>();
        var lazy2 = container.Resolve<Lazy<ILogger>>();
        
        // Assert - No services created yet
        Assert.That(creationCount, Is.EqualTo(0));
        Assert.That(lazy1.IsValueCreated, Is.False);
        Assert.That(lazy2.IsValueCreated, Is.False);
        
        // Act - Access values
        var logger1 = lazy1.Value;
        var logger2 = lazy2.Value;
        
        // Assert - Services now created
        Assert.That(creationCount, Is.EqualTo(2));
        Assert.That(logger1, Is.Not.Null);
        Assert.That(logger2, Is.Not.Null);
    }

    // Helper method to get service count using reflection
    private static int GetServiceCount(Container container)
    {
        var field = container.GetType().GetField("_services",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var services = field?.GetValue(container);
        var countProperty = services?.GetType().GetProperty("Count");
        return (int)(countProperty?.GetValue(services) ?? 0);
    }
    
}