using System.Reflection;

namespace SteamDiContainer.Tools;

public static class ToolLoader
{
    private static IEnumerable<Type> LoadToolsFromAssembly(Assembly assembly)
        => assembly.GetTypes()
            .Where(t => typeof(ITool).IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false });

    public static IEnumerable<Type> LoadToolsFromCurrentAssembly()
        => LoadToolsFromAssembly(Assembly.GetExecutingAssembly());
}