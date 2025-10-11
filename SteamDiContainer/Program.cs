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
    public static void Main()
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
            Console.WriteLine($"Fatal error: {ex.Message}");
            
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
        container.Register<HelloWorldTool>();
        container.Register<MathTool>();
        container.Register<FileStatsTool>();
        container.Register<WeatherTool>();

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
        Console.WriteLine("   MathTool created successfully with injected dependencies");
        Console.WriteLine($"   MathTool name: {mathTool.Name}");
        Console.WriteLine();

        // Demonstrate Lazy<T> support
        Console.WriteLine("4. Lazy<T> Support:");
        var lazyLogger = container.Resolve<Lazy<ILogger>>();
        Console.WriteLine($"   Lazy<ILogger> created: {lazyLogger != null}");
        Console.WriteLine($"   Lazy value accessed: {lazyLogger?.Value != null}");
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
            circularContainer.Register<ICircularA, CircularA>();
            circularContainer.Register<ICircularB, CircularB>();
            
            circularContainer.Resolve<ICircularA>();
            Console.WriteLine("ERROR: Circular dependency should have been detected!");
        }
        catch (CircularDependencyException ex)
        {
            Console.WriteLine($"Circular dependency detected: {ex.Message}");
        }
        Console.WriteLine();

        // Demonstrate scoped services
        Console.WriteLine("7. Scoped Services Demonstration:");
        try
        {
            // Register a scoped service
            container.Register<IScopedService, ScopedService>(ServiceLifetime.Scoped);
            
            // Try to resolve outside scope - should throw
            try
            {
                container.Resolve<IScopedService>();
                Console.WriteLine("ERROR: Should have thrown exception for scoped service outside scope!");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("   ✓ Correctly throws exception when resolving scoped service outside scope");
            }
            
            // Resolve within scope
            using var scope = container.CreateScope();
            var scoped1 = scope.ServiceProvider.Resolve<IScopedService>();
            var scoped2 = scope.ServiceProvider.Resolve<IScopedService>();
            Console.WriteLine($"   Same instance within scope: {ReferenceEquals(scoped1, scoped2)}");
                
            // Create another scope
            using var scope2 = container.CreateScope();
            var scoped3 = scope2.ServiceProvider.Resolve<IScopedService>();
            Console.WriteLine($"   Different instance in different scope: {!ReferenceEquals(scoped1, scoped3)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error in scoped services demo: {ex.Message}");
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
    
    private interface IScopedService;
    
    private class ScopedService : IScopedService;
}
