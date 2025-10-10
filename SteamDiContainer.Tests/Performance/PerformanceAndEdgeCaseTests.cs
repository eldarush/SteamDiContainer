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
    [Test]
    public void Container_HighVolumeResolution_ShouldPerformWell()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        
        const int iterations = 1000;
        
        // Act
        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < iterations; i++)
        {
            var tool = container.Resolve<HelloWorldTool>();
            Assert.NotNull(tool);
        }
        
        stopwatch.Stop();
        
        // Assert - Should complete within reasonable time (adjust threshold as needed)
        Assert.Less(stopwatch.ElapsedMilliseconds, 1000, 
            $"High volume resolution took {stopwatch.ElapsedMilliseconds}ms, expected < 1000ms");
    }

    [Test]
    public void Container_ConcurrentAccess_ShouldBeThreadSafe()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        
        const int threadCount = 10;
        const int iterationsPerThread = 100;
        var tasks = new Task[threadCount];
        var results = new List<HelloWorldTool>[threadCount];
        
        // Act
        for (int i = 0; i < threadCount; i++)
        {
            var threadIndex = i;
            results[threadIndex] = new List<HelloWorldTool>();
            
            tasks[threadIndex] = Task.Run(() =>
            {
                for (int j = 0; j < iterationsPerThread; j++)
                {
                    var tool = container.Resolve<HelloWorldTool>();
                    results[threadIndex].Add(tool);
                }
            });
        }
        
        Task.WaitAll(tasks);
        
        // Assert
        for (int i = 0; i < threadCount; i++)
        {
            Assert.AreEqual(iterationsPerThread, results[i].Count);
            foreach (var tool in results[i])
            {
                Assert.NotNull(tool);
            }
        }
        
        // Verify singleton behavior across threads
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        Assert.AreEqual(logger1, logger2);
    }

    [Test]
    public void Container_DeepDependencyChain_ShouldResolve()
    {
        // Arrange
        var container = new Container();
        container.Register<ILevel1, Level1>(ServiceLifetime.Transient);
        container.Register<ILevel2, Level2>(ServiceLifetime.Transient);
        container.Register<ILevel3, Level3>(ServiceLifetime.Transient);
        container.Register<ILevel4, Level4>(ServiceLifetime.Transient);
        container.Register<ILevel5, Level5>(ServiceLifetime.Transient);
        
        // Act
        var service = container.Resolve<ILevel1>();
        
        // Assert
        Assert.That(service, Is.Not.Null);
        Assert.That(service, Is.TypeOf<Level1>());
    }

    [Test]
    public void Container_CircularDependency_ShouldThrowMeaningfulException()
    {
        // Arrange
        var container = new Container();
        container.Register<ICircularA, CircularA>(ServiceLifetime.Transient);
        container.Register<ICircularB, CircularB>(ServiceLifetime.Transient);
        
        // Act & Assert
        var exception = Assert.Throws<CircularDependencyException>(
            () => container.Resolve<ICircularA>());
        
        Assert.That(exception.Message, Does.Contain("Circular dependency detected"));
        Assert.That(exception.Message, Does.Contain("CircularA"));
        Assert.That(exception.Message, Does.Contain("CircularB"));
    }

    [Test]
    public void Container_LargeNumberOfServices_ShouldHandleEfficiently()
    {
        // Arrange
        var container = new Container();
        const int serviceCount = 10;
        
        // Register unique services using different generic types
        var typeList = new[] { typeof(int), typeof(string), typeof(double), typeof(float), typeof(long), typeof(short), typeof(byte), typeof(char), typeof(bool), typeof(decimal) };
        for (int i = 0; i < serviceCount; i++)
        {
            var closedGenericType = typeof(TestService<>).MakeGenericType(typeList[i]);
            var registerMethod = typeof(Container)
                .GetMethods()
                .Where(m => m.Name == "Register" 
                    && m.IsGenericMethodDefinition 
                    && m.GetGenericArguments().Length == 1
                    && m.GetParameters().Length == 1
                    && m.GetParameters()[0].ParameterType == typeof(ServiceLifetime))
                .FirstOrDefault();
            var genericRegister = registerMethod!.MakeGenericMethod(closedGenericType);
            genericRegister.Invoke(container, new object[] { ServiceLifetime.Transient });
        }
        
        // Act & Assert - Should handle service registration efficiently
        Assert.That(GetServiceCount(container), Is.EqualTo(serviceCount));
    }

    [Test]
    public void Container_NullInputs_ShouldHandleGracefully()
    {
        // Arrange
        var container = new Container();
        
        // Act & Assert - Null type resolution
        Assert.Throws<ArgumentNullException>(() => container.Resolve(null!));
        
        // Null factory registration
        Assert.Throws<ArgumentNullException>(() => 
            container.Register<ILogger>((Func<IContainer, ILogger>)null!, ServiceLifetime.Singleton));
    }

    [Test]
    public void Container_UnregisteredService_ShouldProvideHelpfulError()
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
    public void Container_FactoryThrowsException_ShouldPropagateCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger>(_ => throw new InvalidOperationException("Factory error"), 
            ServiceLifetime.Transient);
        
        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => container.Resolve<ILogger>());
        
        Assert.That(exception.Message, Is.EqualTo("Factory error"));
    }

    [Test]
    public void Lazy_Services_ShouldDeferCreationProperly()
    {
        // Arrange
        var container = new Container();
        var creationCount = 0;
        
        container.Register<ILogger>(_ => 
        {
            creationCount++;
            return new ConsoleLogger();
        }, ServiceLifetime.Transient);
        
        // Act
        var lazy1 = container.Resolve<Lazy<ILogger>>();
        var lazy2 = container.Resolve<Lazy<ILogger>>();
        
        // Assert - No services created yet
        Assert.That(creationCount, Is.EqualTo(0));
        Assert.That(lazy1.IsValueCreated, Is.False);
        Assert.That(lazy2.IsValueCreated, Is.False);
        
        // Access values
        var logger1 = lazy1.Value;
        var logger2 = lazy2.Value;
        
        // Assert - Services now created
        Assert.That(creationCount, Is.EqualTo(2));
        Assert.NotNull(logger1);
        Assert.NotNull(logger2);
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

    // Test classes for deep dependency chain
    public interface ILevel1 { }
    public interface ILevel2 { }
    public interface ILevel3 { }
    public interface ILevel4 { }
    public interface ILevel5 { }

    public class Level1 : ILevel1
    {
        public Level1(ILevel2 level2) { }
    }

    public class Level2 : ILevel2
    {
        public Level2(ILevel3 level3) { }
    }

    public class Level3 : ILevel3
    {
        public Level3(ILevel4 level4) { }
    }

    public class Level4 : ILevel4
    {
        public Level4(ILevel5 level5) { }
    }

    public class Level5 : ILevel5 { }

    // Test classes for circular dependency
    public interface ICircularA { }
    public interface ICircularB { }

    public class CircularA : ICircularA
    {
        public CircularA(ICircularB b) { }
    }

    public class CircularB : ICircularB
    {
        public CircularB(ICircularA a) { }
    }

    // Test classes for large service count
    public class TestService<T> { }

    // Test interface for unregistered service
    public interface IUnregisteredService { }
}