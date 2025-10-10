using System.Reflection;

namespace SteamDiContainer.Tools;

public class ToolLoader
{
    public static IEnumerable<Type> LoadToolsFromAssembly(Assembly assembly)
    {
        return assembly.GetTypes()
            .Where(t => typeof(ITool).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
    }

    public static IEnumerable<Type> LoadToolsFromCurrentAssembly()
    {
        return LoadToolsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public static IEnumerable<Type> LoadToolsFromDirectory(string directory)
    {
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException($"Directory not found: {directory}");
        }

        var toolTypes = new List<Type>();
        var assemblies = Directory.GetFiles(directory, "*.dll")
            .Select(Assembly.LoadFrom);

        foreach (var assembly in assemblies)
        {
            toolTypes.AddRange(LoadToolsFromAssembly(assembly));
        }

        return toolTypes;
    }
}
