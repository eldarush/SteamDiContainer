using NUnit.Framework;
using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Exceptions;
using SteamDiContainer.Services;

namespace SteamDiContainer.Tests.Unit;

/// <summary>
/// Comprehensive test suite for the DI Container functionality
/// </summary>
[TestFixture]
public class ContainerTests
{
    /// <summary>
    /// Tests basic service registration and resolution
    /// </summary>
    [Test]
    public void Register_ValidService_ReturnsCorrectInstance()
    {
        // Arrange
        var container = new Container();

        // Act
        container.Register<ITestInterface, TestImplementation>();
        var result = container.Resolve<ITestInterface>();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.InstanceOf<TestImplementation>());
    }

    /// <summary>
    /// Tests singleton lifetime behavior
    /// </summary>
    [Test]
    public void Register_SingletonService_ReturnsSameInstance()
    {
        // Arrange
        var container = new Container();

        // Act
        container.Register<ITestInterface, TestImplementation>(ServiceLifetime.Singleton);
        var instance1 = container.Resolve<ITestInterface>();
        var instance2 = container.Resolve<ITestInterface>();

        // Assert
        Assert.That(instance1, Is.Not.Null);
        Assert.That(instance2, Is.Not.Null);
        Assert.That(instance2, Is.SameAs(instance1));
    }

    /// <summary>
    /// Tests transient lifetime behavior
    /// </summary>
    [Test]
    public void Register_TransientService_ReturnsDifferentInstances()
    {
        // Arrange
        var container = new Container();

        // Act
        container.Register<ITestInterface, TestImplementation>();
        var instance1 = container.Resolve<ITestInterface>();
        var instance2 = container.Resolve<ITestInterface>();

        // Assert
        Assert.That(instance1, Is.Not.Null);
        Assert.That(instance2, Is.Not.Null);
        Assert.That(instance1, Is.Not.SameAs(instance2));
    }

    /// <summary>
    /// Tests constructor injection
    /// </summary>
    [Test]
    public void Resolve_ServiceWithDependency_InjectsCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>();
        container.Register<ServiceWithDependency>();

        // Act
        var service = container.Resolve<ServiceWithDependency>();

        // Assert
        Assert.That(service, Is.Not.Null);
        Assert.That(service.Logger, Is.Not.Null);
        Assert.That(service.Logger, Is.InstanceOf<ConsoleLogger>());
    }

    /// <summary>
    /// Tests Lazy<T> support
    /// </summary>
    [Test]
    public void Resolve_LazyService_DeferredCreation()
    {
        // Arrange
        var container = new Container();
        container.Register<ITestInterface, TestImplementation>();

        // Act
        var lazyService = container.Resolve<Lazy<ITestInterface>>();

        // Assert - Before accessing value
        Assert.That(lazyService, Is.Not.Null);
        Assert.That(lazyService.IsValueCreated, Is.False);
        
        // Act - Access the value
        var service = lazyService.Value;

        // Assert - After accessing value
        Assert.That(service, Is.Not.Null);
        Assert.That(lazyService.IsValueCreated, Is.True);
        Assert.That(service, Is.InstanceOf<TestImplementation>());
    }

    /// <summary>
    /// Tests factory registration
    /// </summary>
    [Test]
    public void Register_FactoryService_ReturnsCorrectInstance()
    {
        // Arrange
        var container = new Container();

        // Act
        container.Register<ITestInterface>(_ => new TestImplementation());
        var result = container.Resolve<ITestInterface>();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.InstanceOf<TestImplementation>());
    }

    /// <summary>
    /// Tests circular dependency detection
    /// </summary>
    [Test]
    public void Resolve_CircularDependency_ThrowsException()
    {
        // Arrange
        var container = new Container();
        container.Register<ICircularA, CircularA>();
        container.Register<ICircularB, CircularB>();

        // Act & Assert
        var exception = Assert.Throws<CircularDependencyException>(() => container.Resolve<ICircularA>());
        Assert.That(exception.Message, Does.Contain("Circular dependency detected"));
    }

    /// <summary>
    /// Tests unregistered service resolution
    /// </summary>
    [Test]
    public void Resolve_UnregisteredService_ThrowsException()
    {
        // Arrange
        var container = new Container();

        // Act & Assert
        Assert.Throws<ServiceResolutionException>(() => container.Resolve<IUnregisteredInterface>());
    }

    /// <summary>
    /// Tests concrete type registration
    /// </summary>
    [Test]
    public void Register_ConcreteType_ReturnsCorrectInstance()
    {
        // Arrange
        var container = new Container();

        // Act
        container.Register<ConcreteClass>();
        var result = container.Resolve<ConcreteClass>();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.InstanceOf<ConcreteClass>());
    }

    /// <summary>
    /// Tests service registration check
    /// </summary>
    [Test]
    public void IsRegistered_ValidService_ReturnsTrue()
    {
        // Arrange
        var container = new Container();

        // Act
        container.Register<ITestInterface, TestImplementation>();

        // Assert
        Assert.That(container.IsRegistered<ITestInterface>(), Is.True);
        Assert.That(container.IsRegistered(typeof(ITestInterface)), Is.True);
        Assert.That(container.IsRegistered<IUnregisteredInterface>(), Is.False);
        Assert.That(container.IsRegistered(typeof(IUnregisteredInterface)), Is.False);
    }

    /// <summary>
    /// Tests nested dependency resolution
    /// </summary>
    [Test]
    public void Resolve_NestedDependencies_ResolvesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>();
        container.Register<ITestInterface, TestImplementation>();
        container.Register<ServiceWithNestedDependency>();

        // Act
        var service = container.Resolve<ServiceWithNestedDependency>();

        // Assert
        Assert.That(service, Is.Not.Null);
        Assert.That(service.ServiceWithDependency, Is.Not.Null);
        Assert.That(service.ServiceWithDependency.Logger, Is.Not.Null);
        Assert.That(service.TestService, Is.Not.Null);
    }

    /// <summary>
    /// Tests multiple constructors - should pick the one with most parameters
    /// </summary>
    [Test]
    public void Resolve_MultipleConstructors_UsesGreedyConstructor()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>();
        container.Register<ServiceWithMultipleConstructors>();

        // Act
        var service = container.Resolve<ServiceWithMultipleConstructors>();

        // Assert
        Assert.That(service, Is.Not.Null);
        Assert.That(service.Logger, Is.Not.Null); // Should have used constructor with logger parameter
    }

    // Test interfaces and classes
    public interface ITestInterface { }
    public interface IUnregisteredInterface { }

    public class TestImplementation : ITestInterface { }

    public class ConcreteClass { }

    public class ServiceWithDependency
    {
        public ILogger Logger { get; }

        public ServiceWithDependency(ILogger logger)
        {
            Logger = logger;
        }
    }

    public class ServiceWithNestedDependency
    {
        public ServiceWithDependency ServiceWithDependency { get; }
        public ITestInterface TestService { get; }

        public ServiceWithNestedDependency(ServiceWithDependency serviceWithDependency, ITestInterface testService)
        {
            ServiceWithDependency = serviceWithDependency;
            TestService = testService;
        }
    }

    public class ServiceWithMultipleConstructors
    {
        public ILogger? Logger { get; }

        public ServiceWithMultipleConstructors()
        {
            Logger = null;
        }

        public ServiceWithMultipleConstructors(ILogger logger)
        {
            Logger = logger;
        }
    }

    // Circular dependency test classes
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
}