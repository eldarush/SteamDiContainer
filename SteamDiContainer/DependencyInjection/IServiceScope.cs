namespace SteamDiContainer.DependencyInjection;

public interface IServiceScope : IDisposable
{
    IContainer ServiceProvider { get; }
}
