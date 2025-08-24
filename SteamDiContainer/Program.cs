using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;
using SteamDiContainer.Exceptions;

namespace SteamDiContainer;

/// <summary>
/// Main program class that demonstrates the custom DI container and modular tool system
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry point of the application
    /// </summary>
    /// <param name="args">Command line arguments</param>
    public static void Main(string[] args)
    {
        Console.WriteLine("Steam DI Container & Modular Tool System");
        Console.WriteLine("=======================================");
        Console.WriteLine();

        try
        {
            // Create and configure the DI container
            var container = ConfigureServices();

            // Demonstrate the container functionality
            DemonstrateContainerFeatures(container);

            // Create and run the tool system
            var logger = container.Resolve<ILogger>();
            var toolRunner = new ToolRunner(container, logger);
            
            logger.LogInfo("Application started successfully.");
            
            // Run the interactive tool system
            toolRunner.Run();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Fatal error: {ex.Message}");
            Console.ResetColor();
            
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// Configures all services in the DI container
    /// </summary>
    /// <returns>Configured container instance</returns>
    private static IContainer ConfigureServices()
    {
        var container = new Container();

        // Register core services
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);

        // Register math-related services
        container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>(ServiceLifetime.Singleton);
        container.Register<IInputValidator, InputValidator>(ServiceLifetime.Singleton);
        container.Register<IBasicCalculator, BasicCalculator>(ServiceLifetime.Singleton);

        // Register weather-related services
        container.Register<IHttpClientWrapper, HttpClientWrapper>(ServiceLifetime.Singleton);
        container.Register<IWeatherService, WeatherApiComService>(ServiceLifetime.Singleton);

        // Register all tools as transient (new instance each time)
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        container.Register<MathTool>(ServiceLifetime.Transient);
        container.Register<FileStatsTool>(ServiceLifetime.Transient);
        container.Register<WeatherTool>(ServiceLifetime.Transient);

        // You can also register services using factory functions
        // container.Register<ILogger>(c => new ConsoleLogger(), ServiceLifetime.Singleton);

        return container;
    }

    /// <summary>
    /// Demonstrates various features of the DI container
    /// </summary>
    /// <param name="container">The configured container</param>
    private static void DemonstrateContainerFeatures(IContainer container)
    {
        Console.WriteLine("=== DI Container Feature Demonstration ===");
        Console.WriteLine();

        // Demonstrate singleton behavior
        Console.WriteLine("1. Singleton Behavior:");
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        Console.WriteLine($"   Same logger instance: {ReferenceEquals(logger1, logger2)}");
        Console.WriteLine();

        // Demonstrate transient behavior
        Console.WriteLine("2. Transient Behavior:");
        var tool1 = container.Resolve<HelloWorldTool>();
        var tool2 = container.Resolve<HelloWorldTool>();
        Console.WriteLine($"   Different tool instances: {!ReferenceEquals(tool1, tool2)}");
        Console.WriteLine();

        // Demonstrate constructor injection
        Console.WriteLine("3. Constructor Injection:");
        var mathTool = container.Resolve<MathTool>();
        Console.WriteLine($"   MathTool created successfully with injected dependencies");
        Console.WriteLine();

        // Demonstrate Lazy<T> support
        Console.WriteLine("4. Lazy<T> Support:");
        var lazyLogger = container.Resolve<Lazy<ILogger>>();
        Console.WriteLine($"   Lazy<ILogger> created: {lazyLogger != null}");
        Console.WriteLine($"   Lazy value accessed: {lazyLogger.Value != null}");
        Console.WriteLine();

        // Demonstrate service registration check
        Console.WriteLine("5. Service Registration Check:");
        Console.WriteLine($"   ILogger registered: {container.IsRegistered<ILogger>()}");
        Console.WriteLine($"   MathTool registered: {container.IsRegistered<MathTool>()}");
        Console.WriteLine($"   UnregisteredService registered: {container.IsRegistered<UnregisteredService>()}");
        Console.WriteLine();

        // Demonstrate circular dependency detection
        Console.WriteLine("6. Circular Dependency Detection:");
        try
        {
            // Register circular dependencies for demonstration
            var circularContainer = new Container();
            circularContainer.Register<ICircularA, CircularA>(ServiceLifetime.Transient);
            circularContainer.Register<ICircularB, CircularB>(ServiceLifetime.Transient);
            
            circularContainer.Resolve<ICircularA>();
            Console.WriteLine("   ERROR: Circular dependency should have been detected!");
        }
        catch (CircularDependencyException ex)
        {
            Console.WriteLine($"   ✓ Circular dependency detected: {ex.Message}");
        }
        Console.WriteLine();

        Console.WriteLine("=== Feature Demonstration Complete ===");
        Console.WriteLine();
        Console.WriteLine("Press any key to continue to the tool system...");
        Console.ReadKey();
        Console.Clear();
    }

    // Helper classes for demonstration
    private class UnregisteredService { }
    
    private interface ICircularA { }
    private interface ICircularB { }
    
    private class CircularA : ICircularA
    {
        public CircularA(ICircularB b) { }
    }
    
    private class CircularB : ICircularB
    {
        public CircularB(ICircularA a) { }
    }
}
