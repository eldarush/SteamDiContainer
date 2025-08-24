namespace SteamDiContainer.Exceptions;

/// <summary>
/// Exception thrown when a circular dependency is detected
/// </summary>
public class CircularDependencyException : InvalidOperationException
{
    public CircularDependencyException(string message) : base(message)
    {
    }

    public CircularDependencyException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when a service cannot be resolved
/// </summary>
public class ServiceResolutionException : InvalidOperationException
{
    public ServiceResolutionException(string message) : base(message)
    {
    }

    public ServiceResolutionException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when a service registration is invalid
/// </summary>
public class ServiceRegistrationException : InvalidOperationException
{
    public ServiceRegistrationException(string message) : base(message)
    {
    }

    public ServiceRegistrationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}