namespace SteamDiContainer.DependencyInjection;

/// <summary>
/// Main interface for the dependency injection container
/// </summary>
public interface IContainer
{
    /// <summary>
    /// Registers a service with the container
    /// </summary>
    /// <typeparam name="TInterface">The interface type to register</typeparam>
    /// <typeparam name="TImplementation">The implementation type</typeparam>
    /// <param name="lifetime">The lifetime of the service</param>
    /// <returns>The container instance for method chaining</returns>
    IContainer Register<TInterface, TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TImplementation : class, TInterface
        where TInterface : class;

    /// <summary>
    /// Registers a service using a factory function
    /// </summary>
    /// <typeparam name="TInterface">The interface type to register</typeparam>
    /// <param name="factory">Factory function to create the service</param>
    /// <param name="lifetime">The lifetime of the service</param>
    /// <returns>The container instance for method chaining</returns>
    IContainer Register<TInterface>(Func<IContainer, TInterface> factory, ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TInterface : class;

    /// <summary>
    /// Registers a concrete type as itself
    /// </summary>
    /// <typeparam name="TImplementation">The concrete type to register</typeparam>
    /// <param name="lifetime">The lifetime of the service</param>
    /// <returns>The container instance for method chaining</returns>
    IContainer Register<TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Transient)
        where TImplementation : class;

    /// <summary>
    /// Resolves a service from the container
    /// </summary>
    /// <typeparam name="T">The type to resolve</typeparam>
    /// <returns>An instance of the requested type</returns>
    T Resolve<T>() where T : class;

    /// <summary>
    /// Resolves a service from the container by type
    /// </summary>
    /// <param name="type">The type to resolve</param>
    /// <returns>An instance of the requested type</returns>
    object Resolve(Type type);

    /// <summary>
    /// Checks if a service is registered
    /// </summary>
    /// <typeparam name="T">The type to check</typeparam>
    /// <returns>True if the service is registered, false otherwise</returns>
    bool IsRegistered<T>() where T : class;

    /// <summary>
    /// Checks if a service is registered by type
    /// </summary>
    /// <param name="type">The type to check</param>
    /// <returns>True if the service is registered, false otherwise</returns>
    bool IsRegistered(Type type);

    /// <summary>
    /// Creates a new service scope
    /// </summary>
    /// <returns>A new service scope</returns>
    IServiceScope CreateScope();

    /// <summary>
    /// Resolves a service asynchronously from the container
    /// </summary>
    /// <typeparam name="T">The type to resolve</typeparam>
    /// <returns>A task containing an instance of the requested type</returns>
    Task<T> ResolveAsync<T>() where T : class;
}