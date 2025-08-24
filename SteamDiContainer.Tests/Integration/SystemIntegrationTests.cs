using NUnit.Framework;
using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;

namespace SteamDiContainer.Tests.Integration;

/// <summary>
/// Integration tests for the complete system interaction
/// </summary>
[TestFixture]
public class SystemIntegrationTests
{
    [Test]
    public void CompleteSystem_ShouldWorkEndToEnd()
    {
        // Arrange - Set up the complete system like the main application
        var container = ConfigureServices();
        
        // Act & Assert - Test complete system initialization
        Assert.IsNotNull(container);
        
        // Test logger resolution
        var logger = container.Resolve<ILogger>();
        Assert.IsNotNull(logger);
        Assert.IsInstanceOf<ConsoleLogger>(logger);
        
        // Test all tools can be resolved
        var helloTool = container.Resolve<HelloWorldTool>();
        var mathTool = container.Resolve<MathTool>();
        var fileTool = container.Resolve<FileStatsTool>();
        var weatherTool = container.Resolve<WeatherTool>();
        
        Assert.IsNotNull(helloTool);
        Assert.IsNotNull(mathTool);
        Assert.IsNotNull(fileTool);
        Assert.IsNotNull(weatherTool);
        
        // Test ToolRunner creation
        var toolRunner = new ToolRunner(container, logger);
        Assert.IsNotNull(toolRunner);
        Assert.AreEqual(4, toolRunner.GetToolCount());
    }

    [Test]
    public void DependencyInjection_ShouldWorkAcrossAllComponents()
    {
        // Arrange
        var container = ConfigureServices();
        var logger = container.Resolve<ILogger>();
        
        // Act - Create all tools through DI
        var tools = new ITool[]
        {
            container.Resolve<HelloWorldTool>(),
            container.Resolve<MathTool>(),
            container.Resolve<FileStatsTool>(),
            container.Resolve<WeatherTool>()
        };
        
        // Assert - All tools should be properly created with dependencies
        foreach (var tool in tools)
        {
            Assert.IsNotNull(tool);
            Assert.IsFalse(string.IsNullOrEmpty(tool.Name));
        }
        
        // Test that all tools share the same logger instance (singleton)
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        Assert.AreSame(logger1, logger2);
    }

    [Test]
    public void LazyInitialization_ShouldWorkForAllTools()
    {
        // Arrange
        var container = ConfigureServices();
        
        // Act - Test lazy initialization for all tools
        var lazyHello = container.Resolve<Lazy<HelloWorldTool>>();
        var lazyMath = container.Resolve<Lazy<MathTool>>();
        var lazyFile = container.Resolve<Lazy<FileStatsTool>>();
        var lazyWeather = container.Resolve<Lazy<WeatherTool>>();
        
        // Assert - None should be created yet
        Assert.IsFalse(lazyHello.IsValueCreated);
        Assert.IsFalse(lazyMath.IsValueCreated);
        Assert.IsFalse(lazyFile.IsValueCreated);
        Assert.IsFalse(lazyWeather.IsValueCreated);
        
        // Access values and verify creation
        var helloTool = lazyHello.Value;
        var mathTool = lazyMath.Value;
        var fileTool = lazyFile.Value;
        var weatherTool = lazyWeather.Value;
        
        Assert.IsTrue(lazyHello.IsValueCreated);
        Assert.IsTrue(lazyMath.IsValueCreated);
        Assert.IsTrue(lazyFile.IsValueCreated);
        Assert.IsTrue(lazyWeather.IsValueCreated);
        
        Assert.IsNotNull(helloTool);
        Assert.IsNotNull(mathTool);
        Assert.IsNotNull(fileTool);
        Assert.IsNotNull(weatherTool);
    }

    [Test]
    public void ToolRunner_ShouldManageAllToolsCorrectly()
    {
        // Arrange
        var container = ConfigureServices();
        var logger = container.Resolve<ILogger>();
        var toolRunner = new ToolRunner(container, logger);
        
        // Act
        var toolCount = toolRunner.GetToolCount();
        var toolInfo = toolRunner.GetToolInformation();
        
        // Assert
        Assert.AreEqual(4, toolCount);
        Assert.AreEqual(4, toolInfo.Count);
        
        var expectedTools = new[] { "HelloWorldTool", "MathTool", "FileStatsTool", "WeatherTool" };
        foreach (var expectedTool in expectedTools)
        {
            CollectionAssert.Contains(toolInfo.Keys, expectedTool);
        }
    }

    [Test]
    public void FileStatsTool_Integration_WithRealFile()
    {
        // Arrange
        var container = ConfigureServices();
        var fileTool = container.Resolve<FileStatsTool>();
        
        // Create a test file with known content
        var testFilePath = Path.GetTempFileName();
        var testContent = "Line 1 with some words\nLine 2 with different words\nLine 3 final line";
        File.WriteAllText(testFilePath, testContent);
        
        try
        {
            // Act - Simulate file input
            var input = testFilePath + "\n";
            var inputReader = new StringReader(input);
            Console.SetIn(inputReader);
            
            // Assert - Should not throw
            Assert.DoesNotThrow(() => fileTool.Execute());
        }
        finally
        {
            File.Delete(testFilePath);
        }
    }

    [Test]
    public void ServiceLifetimes_ShouldBehaveProperly()
    {
        // Arrange
        var container = ConfigureServices();
        
        // Act & Assert - Singleton logger
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        Assert.AreSame(logger1, logger2);
        
        // Act & Assert - Transient tools
        var tool1 = container.Resolve<HelloWorldTool>();
        var tool2 = container.Resolve<HelloWorldTool>();
        Assert.AreNotSame(tool1, tool2);
    }

    [Test]
    public void ComplexDependencyGraph_ShouldResolve()
    {
        // Arrange
        var container = new Container();
        
        // Set up complex dependency chain
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        
        // Register math services for MathTool
        container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>(ServiceLifetime.Transient);
        container.Register<IInputValidator, InputValidator>(ServiceLifetime.Transient);
        container.Register<IBasicCalculator, BasicCalculator>(ServiceLifetime.Transient);
        
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        container.Register<MathTool>(ServiceLifetime.Transient);
        
        // Create a service that depends on multiple tools
        container.Register<ComplexService>(ServiceLifetime.Transient);
        
        // Act
        var complexService = container.Resolve<ComplexService>();
        
        // Assert
        Assert.IsNotNull(complexService);
        Assert.IsNotNull(complexService.HelloTool);
        Assert.IsNotNull(complexService.MathTool);
        Assert.IsNotNull(complexService.Logger);
    }

    private static Container ConfigureServices()
    {
        var container = new Container();

        // Register core services
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);

        // Register math services for enhanced MathTool
        container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>(ServiceLifetime.Transient);
        container.Register<IInputValidator, InputValidator>(ServiceLifetime.Transient);
        container.Register<IBasicCalculator, BasicCalculator>(ServiceLifetime.Transient);

        // Register weather services for enhanced WeatherTool
        container.Register<IHttpClientWrapper, HttpClientWrapper>(ServiceLifetime.Transient);
        container.Register<IWeatherService, OpenWeatherMapService>(ServiceLifetime.Transient);

        // Register all tools as transient
        container.Register<HelloWorldTool>(ServiceLifetime.Transient);
        container.Register<MathTool>(ServiceLifetime.Transient);
        container.Register<FileStatsTool>(ServiceLifetime.Transient);
        container.Register<WeatherTool>(ServiceLifetime.Transient);

        return container;
    }

    // Helper class for complex dependency testing
    public class ComplexService
    {
        public HelloWorldTool HelloTool { get; }
        public MathTool MathTool { get; }
        public ILogger Logger { get; }

        public ComplexService(HelloWorldTool helloTool, MathTool mathTool, ILogger logger)
        {
            HelloTool = helloTool;
            MathTool = mathTool;
            Logger = logger;
        }
    }
}