using System.Collections.Concurrent;
using System.Reflection;
using SteamDiContainer.Exceptions;

namespace SteamDiContainer.DependencyInjection;

/// <summary>
/// Main implementation of the dependency injection container
/// </summary>
public class Container : IContainer
{
    private readonly ConcurrentDictionary<Type, ServiceDescriptor> _services;
    private readonly ThreadLocal<HashSet<Type>> _resolutionStack;
    private readonly AsyncLocal<ServiceScope?> _currentScope;

    /// <summary>
    /// Initializes a new instance of the Container class
    /// </summary>
    public Container()
    {
        _services = new ConcurrentDictionary<Type, ServiceDescriptor>();
        _resolutionStack = new ThreadLocal<HashSet<Type>>(() => new HashSet<Type>());
        _currentScope = new AsyncLocal<ServiceScope?>();
    }

    /// <summary>
    /// Creates a new service scope
    /// </summary>
    public IServiceScope CreateScope()
    {
        var parentScope = _currentScope.Value;
        var scope = new ServiceScope(this, parentScope);
        _currentScope.Value = scope;
        return scope;
    }

    /// <summary>
    /// Restores the parent scope after disposal (internal use only)
    /// </summary>
    internal void RestoreScopeAfterDisposal(ServiceScope? parentScope)
    {
        _currentScope.Value = parentScope;
    }

    /// <summary>
    /// Resolves a service asynchronously from the container
    /// </summary>
    public Task<T> ResolveAsync<T>() where T : class
    {
        return Task.FromResult(Resolve<T>());
    }

    /// <summary>
    /// Registers a service with the container
    /// </summary>
    public IContainer Register<TInterface, TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TImplementation : class, TInterface
        where TInterface : class
    {
        if (typeof(TInterface) == null) throw new ArgumentNullException(nameof(TInterface));
        if (typeof(TImplementation) == null) throw new ArgumentNullException(nameof(TImplementation));
        var serviceDescriptor = new ServiceDescriptor(typeof(TInterface), typeof(TImplementation), lifetime);
        _services.AddOrUpdate(typeof(TInterface), serviceDescriptor, (key, existing) => serviceDescriptor);
        return this;
    }

    /// <summary>
    /// Registers a service using a factory function
    /// </summary>
    public IContainer Register<TInterface>(Func<IContainer, TInterface> factory, ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TInterface : class
    {
        if (factory == null) throw new ArgumentNullException(nameof(factory));
        var serviceDescriptor = new ServiceDescriptor(typeof(TInterface), container => factory(container), lifetime);
        _services.AddOrUpdate(typeof(TInterface), serviceDescriptor, (key, existing) => serviceDescriptor);
        return this;
    }

    /// <summary>
    /// Registers a concrete type as itself
    /// </summary>
    public IContainer Register<TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TImplementation : class
    {
        if (typeof(TImplementation) == null) throw new ArgumentNullException(nameof(TImplementation));
        var serviceDescriptor = new ServiceDescriptor(typeof(TImplementation), typeof(TImplementation), lifetime);
        _services.AddOrUpdate(typeof(TImplementation), serviceDescriptor, (key, existing) => serviceDescriptor);
        return this;
    }

    /// <summary>
    /// Resolves a service from the container
    /// </summary>
    public T Resolve<T>() where T : class
    {
        return (T)Resolve(typeof(T));
    }

    /// <summary>
    /// Resolves a service from the container by type
    /// </summary>
    public object Resolve(Type type)
    {
        if (type == null)
            throw new ArgumentNullException(nameof(type));
        // Handle Lazy<T> types
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Lazy<>))
        {
            return CreateLazy(type);
        }

        return ResolveInternal(type);
    }

    /// <summary>
    /// Internal resolution method with circular dependency detection
    /// </summary>
    private object ResolveInternal(Type type)
    {
        // Check for circular dependencies
        if (_resolutionStack.Value!.Contains(type))
        {
            var dependencyChain = string.Join(" -> ", _resolutionStack.Value.Select(t => t.Name));
            throw new CircularDependencyException(
                $"Circular dependency detected: {dependencyChain} -> {type.Name}");
        }

        // Add current type to resolution stack
        _resolutionStack.Value.Add(type);

        try
        {
            // Try to find registered service
            if (_services.TryGetValue(type, out var serviceDescriptor))
            {
                return CreateInstance(serviceDescriptor);
            }

            // If not registered, try to create concrete type
            if (!type.IsInterface && !type.IsAbstract)
            {
                return CreateInstance(type);
            }

            throw new ServiceResolutionException($"Service of type '{type.Name}' is not registered and cannot be resolved.");
        }
        finally
        {
            // Remove current type from resolution stack
            _resolutionStack.Value.Remove(type);
        }
    }

    /// <summary>
    /// Creates an instance based on the service descriptor
    /// </summary>
    private object CreateInstance(ServiceDescriptor serviceDescriptor)
    {
        // Handle singleton lifetime
        if (serviceDescriptor.Lifetime == ServiceLifetime.Singleton)
        {
            if (serviceDescriptor.SingletonInstance != null)
            {
                return serviceDescriptor.SingletonInstance;
            }

            lock (serviceDescriptor)
            {
                if (serviceDescriptor.SingletonInstance != null)
                {
                    return serviceDescriptor.SingletonInstance;
                }

                var instance = CreateInstanceInternal(serviceDescriptor);
                serviceDescriptor.SingletonInstance = instance;
                return instance;
            }
        }

        // Handle scoped lifetime
        if (serviceDescriptor.Lifetime == ServiceLifetime.Scoped)
        {
            var currentScope = _currentScope.Value;
            if (currentScope == null)
            {
                throw new InvalidOperationException($"Cannot resolve scoped service '{serviceDescriptor.ServiceType.Name}' outside of a scope.");
            }

            return currentScope.ScopedInstances.GetOrAdd(serviceDescriptor.ServiceType, _ => CreateInstanceInternal(serviceDescriptor));
        }

        // Handle transient lifetime
        return CreateInstanceInternal(serviceDescriptor);
    }

    /// <summary>
    /// Internal method to create instances
    /// </summary>
    private object CreateInstanceInternal(ServiceDescriptor serviceDescriptor)
    {
        // Use factory if provided
        if (serviceDescriptor.Factory != null)
        {
            return serviceDescriptor.Factory(this);
        }

        // Create instance using reflection
        if (serviceDescriptor.ImplementationType != null)
        {
            return CreateInstance(serviceDescriptor.ImplementationType);
        }

        throw new ServiceResolutionException($"Cannot create instance for service '{serviceDescriptor.ServiceType.Name}'. No implementation type or factory provided.");
    }

    /// <summary>
    /// Creates an instance of the specified type using constructor injection
    /// </summary>
    private object CreateInstance(Type type)
    {
        var constructors = type.GetConstructors();
        
        if (constructors.Length == 0)
        {
            throw new ServiceResolutionException($"No public constructors found for type '{type.Name}'.");
        }

        // Find the constructor with the most parameters (greedy constructor selection)
        var constructor = constructors.OrderByDescending(c => c.GetParameters().Length).First();
        var parameters = constructor.GetParameters();

        if (parameters.Length == 0)
        {
            return Activator.CreateInstance(type)!;
        }

        // Resolve constructor parameters
        var parameterInstances = new object[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            var parameterType = parameters[i].ParameterType;
            parameterInstances[i] = ResolveInternal(parameterType);
        }

        return constructor.Invoke(parameterInstances);
    }

    /// <summary>
    /// Creates a Lazy<T> wrapper for the specified type
    /// </summary>
    private object CreateLazy(Type lazyType)
    {
        var innerType = lazyType.GetGenericArguments()[0];
        var lazyConstructor = lazyType.GetConstructor(new[] { typeof(Func<>).MakeGenericType(innerType) });
        
        if (lazyConstructor == null)
        {
            throw new ServiceResolutionException($"Cannot create Lazy<{innerType.Name}> - constructor not found.");
        }

        // Create factory delegate
        var factoryMethod = typeof(Container).GetMethod(nameof(CreateLazyFactory), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(innerType);
        var factory = factoryMethod.Invoke(this, null);

        return lazyConstructor.Invoke(new[] { factory });
    }

    /// <summary>
    /// Creates a factory function for Lazy<T>
    /// </summary>
    private Func<T> CreateLazyFactory<T>() where T : class
    {
        return () => Resolve<T>();
    }

    /// <summary>
    /// Checks if a service is registered
    /// </summary>
    public bool IsRegistered<T>() where T : class
    {
        return IsRegistered(typeof(T));
    }

    /// <summary>
    /// Checks if a service is registered by type
    /// </summary>
    public bool IsRegistered(Type type)
    {
        return _services.ContainsKey(type);
    }

    /// <summary>
    /// Disposes the container and cleans up resources
    /// </summary>
    public void Dispose()
    {
        // Dispose singleton instances that implement IDisposable
        foreach (var serviceDescriptor in _services.Values)
        {
            if (serviceDescriptor.SingletonInstance is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        _services.Clear();
        _resolutionStack.Dispose();
    }
}