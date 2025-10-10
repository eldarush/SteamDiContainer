namespace SteamDiContainer.DependencyInjection;

/// <summary>
/// Describes how a service should be created and managed by the container
/// </summary>
public class ServiceDescriptor
{
    /// <summary>
    /// Gets the service type (usually an interface or abstract class)
    /// </summary>
    public Type ServiceType { get; }

    /// <summary>
    /// Gets the implementation type (concrete class)
    /// </summary>
    public Type? ImplementationType { get; }

    /// <summary>
    /// Gets the factory function if one was provided
    /// </summary>
    public Func<IContainer, object>? Factory { get; }

    /// <summary>
    /// Gets the lifetime of the service
    /// </summary>
    public ServiceLifetime Lifetime { get; }

    /// <summary>
    /// Gets the singleton instance if this is a singleton service
    /// </summary>
    public object? SingletonInstance { get; set; }

    /// <summary>
    /// Constructor for type-based registration
    /// </summary>
    /// <param name="serviceType">The service type</param>
    /// <param name="implementationType">The implementation type</param>
    /// <param name="lifetime">The service lifetime</param>
    public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
    {
        ServiceType = serviceType ?? throw new ArgumentNullException(nameof(serviceType));
        ImplementationType = implementationType ?? throw new ArgumentNullException(nameof(implementationType));
        Lifetime = lifetime;
        Factory = null;
        SingletonInstance = null;
    }

    /// <summary>
    /// Constructor for factory-based registration
    /// </summary>
    /// <param name="serviceType">The service type</param>
    /// <param name="factory">The factory function</param>
    /// <param name="lifetime">The service lifetime</param>
    public ServiceDescriptor(Type serviceType, Func<IContainer, object> factory, ServiceLifetime lifetime)
    {
        ServiceType = serviceType ?? throw new ArgumentNullException(nameof(serviceType));
        Factory = factory ?? throw new ArgumentNullException(nameof(factory));
        Lifetime = lifetime;
        ImplementationType = null;
        SingletonInstance = null;
    }

    /// <summary>
    /// Creates a transient service descriptor
    /// </summary>
    /// <typeparam name="TService">The service type</typeparam>
    /// <typeparam name="TImplementation">The implementation type</typeparam>
    /// <returns>A new service descriptor</returns>
    public static ServiceDescriptor Transient<TService, TImplementation>()
        where TImplementation : class, TService
        where TService : class
    {
        return new ServiceDescriptor(typeof(TService), typeof(TImplementation), ServiceLifetime.Transient);
    }

    /// <summary>
    /// Creates a singleton service descriptor
    /// </summary>
    /// <typeparam name="TService">The service type</typeparam>
    /// <typeparam name="TImplementation">The implementation type</typeparam>
    /// <returns>A new service descriptor</returns>
    public static ServiceDescriptor Singleton<TService, TImplementation>()
        where TImplementation : class, TService
        where TService : class
    {
        return new ServiceDescriptor(typeof(TService), typeof(TImplementation), ServiceLifetime.Singleton);
    }

    /// <summary>
    /// Creates a transient service descriptor with factory
    /// </summary>
    /// <typeparam name="TService">The service type</typeparam>
    /// <param name="factory">The factory function</param>
    /// <returns>A new service descriptor</returns>
    public static ServiceDescriptor Transient<TService>(Func<IContainer, TService> factory)
        where TService : class
    {
        return new ServiceDescriptor(typeof(TService), container => factory(container), ServiceLifetime.Transient);
    }

    /// <summary>
    /// Creates a singleton service descriptor with factory
    /// </summary>
    /// <typeparam name="TService">The service type</typeparam>
    /// <param name="factory">The factory function</param>
    /// <returns>A new service descriptor</returns>
    public static ServiceDescriptor Singleton<TService>(Func<IContainer, TService> factory)
        where TService : class
    {
        return new ServiceDescriptor(typeof(TService), container => factory(container), ServiceLifetime.Singleton);
    }

    /// <summary>
    /// Creates a scoped service descriptor
    /// </summary>
    /// <typeparam name="TService">The service type</typeparam>
    /// <typeparam name="TImplementation">The implementation type</typeparam>
    /// <returns>A new service descriptor</returns>
    public static ServiceDescriptor Scoped<TService, TImplementation>()
        where TImplementation : class, TService
        where TService : class
    {
        return new ServiceDescriptor(typeof(TService), typeof(TImplementation), ServiceLifetime.Scoped);
    }

    /// <summary>
    /// Creates a scoped service descriptor with factory
    /// </summary>
    /// <typeparam name="TService">The service type</typeparam>
    /// <param name="factory">The factory function</param>
    /// <returns>A new service descriptor</returns>
    public static ServiceDescriptor Scoped<TService>(Func<IContainer, TService> factory)
        where TService : class
    {
        return new ServiceDescriptor(typeof(TService), container => factory(container), ServiceLifetime.Scoped);
    }
}