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
    public void Register_And_Resolve_Service_Should_Work()
    {
        // Arrange
        var container = new Container();
        
        // Act
        container.Register<ITestInterface, TestImplementation>();
        var result = container.Resolve<ITestInterface>();
        
        // Assert
        Assert.NotNull(result);
        Assert.IsInstanceOf<TestImplementation>(result);
    }

    /// <summary>
    /// Tests singleton lifetime behavior
    /// </summary>
    [Test]
    public void Singleton_Services_Should_Return_Same_Instance()
    {
        // Arrange
        var container = new Container();
        
        // Act
        container.Register<ITestInterface, TestImplementation>(ServiceLifetime.Singleton);
        var instance1 = container.Resolve<ITestInterface>();
        var instance2 = container.Resolve<ITestInterface>();
        
        // Assert
        Assert.NotNull(instance1);
        Assert.NotNull(instance2);
        Assert.AreSame(instance1, instance2);
    }

    /// <summary>
    /// Tests transient lifetime behavior
    /// </summary>
    [Test]
    public void Transient_Services_Should_Return_Different_Instances()
    {
        // Arrange
        var container = new Container();
        
        // Act
        container.Register<ITestInterface, TestImplementation>(ServiceLifetime.Transient);
        var instance1 = container.Resolve<ITestInterface>();
        var instance2 = container.Resolve<ITestInterface>();
        
        // Assert
        Assert.NotNull(instance1);
        Assert.NotNull(instance2);
        Assert.That(instance1, Is.Not.SameAs(instance2));
    }

    /// <summary>
    /// Tests constructor injection
    /// </summary>
    [Test]
    public void Constructor_Injection_Should_Work()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>();
        container.Register<ServiceWithDependency>();
        
        // Act
        var service = container.Resolve<ServiceWithDependency>();
        
        // Assert
        Assert.NotNull(service);
        Assert.NotNull(service.Logger);
        Assert.IsInstanceOf<ConsoleLogger>(service.Logger);
    }

    /// <summary>
    /// Tests Lazy<T> support
    /// </summary>
    [Test]
    public void Lazy_Resolution_Should_Work()
    {
        // Arrange
        var container = new Container();
        container.Register<ITestInterface, TestImplementation>();
        
        // Act
        var lazyService = container.Resolve<Lazy<ITestInterface>>();
        
        // Assert
        Assert.NotNull(lazyService);
        Assert.False(lazyService.IsValueCreated);
        
        // Access the value
        var service = lazyService.Value;
        Assert.NotNull(service);
        Assert.True(lazyService.IsValueCreated);
        Assert.IsInstanceOf<TestImplementation>(service);
    }

    /// <summary>
    /// Tests factory registration
    /// </summary>
    [Test]
    public void Factory_Registration_Should_Work()
    {
        // Arrange
        var container = new Container();
        
        // Act
        container.Register<ITestInterface>(c => new TestImplementation());
        var result = container.Resolve<ITestInterface>();
        
        // Assert
        Assert.NotNull(result);
        Assert.IsInstanceOf<TestImplementation>(result);
    }

    /// <summary>
    /// Tests circular dependency detection
    /// </summary>
    [Test]
    public void Circular_Dependency_Should_Throw_Exception()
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
    public void Unregistered_Service_Should_Throw_Exception()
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
    public void Concrete_Type_Registration_Should_Work()
    {
        // Arrange
        var container = new Container();
        
        // Act
        container.Register<ConcreteClass>();
        var result = container.Resolve<ConcreteClass>();
        
        // Assert
        Assert.NotNull(result);
        Assert.IsInstanceOf<ConcreteClass>(result);
    }

    /// <summary>
    /// Tests service registration check
    /// </summary>
    [Test]
    public void IsRegistered_Should_Return_Correct_Result()
    {
        // Arrange
        var container = new Container();
        
        // Act
        container.Register<ITestInterface, TestImplementation>();
        
        // Assert
        Assert.True(container.IsRegistered<ITestInterface>());
        Assert.True(container.IsRegistered(typeof(ITestInterface)));
        Assert.False(container.IsRegistered<IUnregisteredInterface>());
        Assert.False(container.IsRegistered(typeof(IUnregisteredInterface)));
    }

    /// <summary>
    /// Tests nested dependency resolution
    /// </summary>
    [Test]
    public void Nested_Dependencies_Should_Resolve()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>();
        container.Register<ITestInterface, TestImplementation>();
        container.Register<ServiceWithNestedDependency>();
        
        // Act
        var service = container.Resolve<ServiceWithNestedDependency>();
        
        // Assert
        Assert.NotNull(service);
        Assert.NotNull(service.ServiceWithDependency);
        Assert.NotNull(service.ServiceWithDependency.Logger);
        Assert.NotNull(service.TestService);
    }

    /// <summary>
    /// Tests multiple constructors - should pick the one with most parameters
    /// </summary>
    [Test]
    public void Multiple_Constructors_Should_Pick_Greedy_Constructor()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>();
        container.Register<ServiceWithMultipleConstructors>();
        
        // Act
        var service = container.Resolve<ServiceWithMultipleConstructors>();
        
        // Assert
        Assert.NotNull(service);
        Assert.NotNull(service.Logger); // Should have used constructor with logger parameter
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
