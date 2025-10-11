using NUnit.Framework;
using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Services;

namespace SteamDiContainer.Tests.Unit;

[TestFixture]
public class ScopedServicesTests
{
    [Test]
    public void Resolve_ScopedServiceWithinScope_ReturnsSameInstance()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Scoped);

        // Act
        using var scope = container.CreateScope();
        var instance1 = scope.ServiceProvider.Resolve<ILogger>();
        var instance2 = scope.ServiceProvider.Resolve<ILogger>();

        // Assert
        Assert.That(instance1, Is.SameAs(instance2));
    }

    [Test]
    public void Resolve_ScopedServiceBetweenScopes_ReturnsDifferentInstances()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Scoped);

        // Act
        object instance1;
        using (var scope1 = container.CreateScope())
        {
            instance1 = scope1.ServiceProvider.Resolve<ILogger>();
        }

        object instance2;
        using (var scope2 = container.CreateScope())
        {
            instance2 = scope2.ServiceProvider.Resolve<ILogger>();
        }

        // Assert
        Assert.That(instance1, Is.Not.SameAs(instance2));
    }

    [Test]
    public void Resolve_ScopedServiceWithoutScope_ThrowsException()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Scoped);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => container.Resolve<ILogger>());
    }

    [Test]
    public async Task ResolveAsync_ValidService_ReturnsCorrectInstance()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);

        // Act
        var logger = await container.ResolveAsync<ILogger>();

        // Assert
        Assert.That(logger, Is.Not.Null);
        Assert.That(logger, Is.TypeOf<ConsoleLogger>());
    }

    [Test]
    public void CreateScope_DisposableService_DisposesOnScopeEnd()
    {
        // Arrange
        var container = new Container();
        container.Register<DisposableService>(ServiceLifetime.Scoped);

        DisposableService service;
        using (var scope = container.CreateScope())
        {
            service = scope.ServiceProvider.Resolve<DisposableService>();
            Assert.That(service.IsDisposed, Is.False);
        }

        // Assert - service should be disposed after scope ends
        Assert.That(service.IsDisposed, Is.True);
    }

    [Test]
    public void Resolve_ScopedServiceAfterScopeDisposal_ThrowsException()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Scoped);

        // Act - Create and dispose scope
        using (var scope = container.CreateScope())
        {
            var logger = scope.ServiceProvider.Resolve<ILogger>();
            Assert.That(logger, Is.Not.Null);
        }

        // Assert - Should throw outside of scope after disposal
        Assert.Throws<InvalidOperationException>(() => container.Resolve<ILogger>());
    }

    [Test]
    public void CreateScope_NestedScopes_WorkCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Scoped);

        ILogger outerLogger;
        ILogger innerLogger;

        // Act - Create nested scopes
        using (var outerScope = container.CreateScope())
        {
            outerLogger = outerScope.ServiceProvider.Resolve<ILogger>();
            
            using (var innerScope = container.CreateScope())
            {
                innerLogger = innerScope.ServiceProvider.Resolve<ILogger>();
            }
            
            // After inner scope disposed, should still be able to use outer scope
            var outerLogger2 = outerScope.ServiceProvider.Resolve<ILogger>();
            Assert.That(outerLogger2, Is.SameAs(outerLogger));
        }

        // Assert - Instances should be different between scopes
        Assert.That(innerLogger, Is.Not.SameAs(outerLogger));
        
        // After all scopes disposed, should throw
        Assert.Throws<InvalidOperationException>(() => container.Resolve<ILogger>());
    }

    private class DisposableService : IDisposable
    {
        public bool IsDisposed { get; private set; }

        public void Dispose()
        {
            IsDisposed = true;
        }
    }
}
