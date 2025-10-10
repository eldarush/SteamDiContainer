namespace SteamDiContainer.DependencyInjection;

/// <summary>
/// Defines the lifetime of a service in the dependency injection container
/// </summary>
public enum ServiceLifetime
{
    /// <summary>
    /// A new instance is created every time the service is requested
    /// </summary>
    Transient,
    
    /// <summary>
    /// A single instance is created and reused for all requests
    /// </summary>
    Singleton,
    
    /// <summary>
    /// A single instance is created per scope
    /// </summary>
    Scoped
}