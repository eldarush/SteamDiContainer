using System.Collections.Concurrent;

namespace SteamDiContainer.DependencyInjection;

public class ServiceScope : IServiceScope
{
    private readonly Container _rootContainer;
    private readonly ConcurrentDictionary<Type, object> _scopedInstances;
    private readonly ServiceScope? _parentScope;
    private bool _disposed;

    public IContainer ServiceProvider { get; }

    internal ConcurrentDictionary<Type, object> ScopedInstances => _scopedInstances;

    public ServiceScope(Container rootContainer, ServiceScope? parentScope = null)
    {
        _rootContainer = rootContainer ?? throw new ArgumentNullException(nameof(rootContainer));
        _parentScope = parentScope;
        _scopedInstances = new ConcurrentDictionary<Type, object>();
        ServiceProvider = rootContainer;
    }

    public void Dispose()
    {
        if (_disposed) return;
        
        foreach (var instance in _scopedInstances.Values)
        {
            if (instance is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
        
        _scopedInstances.Clear();
        
        _rootContainer.RestoreScopeAfterDisposal(_parentScope);
        
        _disposed = true;
    }
}
