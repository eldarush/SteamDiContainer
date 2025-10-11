using NUnit.Framework;
using SteamDiContainer.DependencyInjection;
using SteamDiContainer.Services;
using SteamDiContainer.Tools;

namespace SteamDiContainer.Tests.Integration;

[TestFixture]
public class SystemIntegrationTests
{
    private class ComplexService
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

    [Test]
    public void Resolve_CompleteSystem_WorksEndToEnd()
    {
        // Arrange
        var container = ConfigureServices();

        // Act
        var logger = container.Resolve<ILogger>();
        var helloTool = container.Resolve<HelloWorldTool>();
        var mathTool = container.Resolve<MathTool>();
        var fileTool = container.Resolve<FileStatsTool>();
        var weatherTool = container.Resolve<WeatherTool>();
        var toolRunner = new ToolRunner(container, logger);

        // Assert
        Assert.That(container, Is.Not.Null);
        Assert.That(logger, Is.Not.Null);
        Assert.That(logger, Is.InstanceOf<ConsoleLogger>());
        Assert.That(helloTool, Is.Not.Null);
        Assert.That(mathTool, Is.Not.Null);
        Assert.That(fileTool, Is.Not.Null);
        Assert.That(weatherTool, Is.Not.Null);
        Assert.That(toolRunner, Is.Not.Null);
        Assert.That(toolRunner.GetToolCount(), Is.EqualTo(4));
    }

    [Test]
    public void Resolve_DependencyInjection_WorksAcrossAllComponents()
    {
        // Arrange
        var container = ConfigureServices();

        // Act
        var tools = new ITool[]
        {
            container.Resolve<HelloWorldTool>(), container.Resolve<MathTool>(), container.Resolve<FileStatsTool>(), container.Resolve<WeatherTool>()
        };

        // Assert
        foreach (var tool in tools)
        {
            Assert.That(tool, Is.Not.Null);
            Assert.That(tool.Name, Is.Not.Null.And.Not.Empty);
        }

        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        Assert.That(logger1, Is.SameAs(logger2));
    }

    [Test]
    public void Resolve_LazyInitialization_WorksForAllTools()
    {
        // Arrange
        var container = ConfigureServices();

        // Act
        var lazyHello = container.Resolve<Lazy<HelloWorldTool>>();
        var lazyMath = container.Resolve<Lazy<MathTool>>();
        var lazyFile = container.Resolve<Lazy<FileStatsTool>>();
        var lazyWeather = container.Resolve<Lazy<WeatherTool>>();

        // Assert (before access)
        Assert.That(lazyHello.IsValueCreated, Is.False);
        Assert.That(lazyMath.IsValueCreated, Is.False);
        Assert.That(lazyFile.IsValueCreated, Is.False);
        Assert.That(lazyWeather.IsValueCreated, Is.False);

        // Act (access lazy values)
        _ = lazyHello.Value;
        _ = lazyMath.Value;
        _ = lazyFile.Value;
        _ = lazyWeather.Value;

        // Assert (after access)
        Assert.That(lazyHello.IsValueCreated, Is.True);
        Assert.That(lazyMath.IsValueCreated, Is.True);
        Assert.That(lazyFile.IsValueCreated, Is.True);
        Assert.That(lazyWeather.IsValueCreated, Is.True);
    }

    [Test]
    public void ToolRunner_ValidContainer_ManagesAllToolsCorrectly()
    {
        // Arrange
        var container = ConfigureServices();
        var logger = container.Resolve<ILogger>();
        var toolRunner = new ToolRunner(container, logger);

        // Act
        var toolCount = toolRunner.GetToolCount();
        var toolInfo = toolRunner.GetToolInformation();

        // Assert
        Assert.That(toolCount, Is.EqualTo(4));
        Assert.That(toolInfo, Has.Count.EqualTo(4));

        var expectedTools = new[]
        {
            "HelloWorldTool", "MathTool", "FileStatsTool", "WeatherTool"
        };
        foreach (var expectedTool in expectedTools)
            Assert.That(toolInfo.Keys, Does.Contain(expectedTool));
    }

    [Test]
    public void FileStatsTool_RealFile_WorksCorrectly()
    {
        // Arrange
        var container = ConfigureServices();
        var fileTool = container.Resolve<FileStatsTool>();
        var testFilePath = Path.GetTempFileName();
        const string testContent = "Line 1 with some words\nLine 2 with different words\nLine 3 final line";
        File.WriteAllText(testFilePath, testContent);

        // Act & Assert
        try
        {
            var input = testFilePath + "\n";
            Console.SetIn(new StringReader(input));
            Assert.That(() => fileTool.Execute(), Throws.Nothing);
        }
        finally
        {
            File.Delete(testFilePath);
        }
    }

    [Test]
    public void Resolve_ServiceLifetimes_BehaveProperly()
    {
        // Arrange
        var container = ConfigureServices();

        // Act
        var logger1 = container.Resolve<ILogger>();
        var logger2 = container.Resolve<ILogger>();
        var tool1 = container.Resolve<HelloWorldTool>();
        var tool2 = container.Resolve<HelloWorldTool>();

        // Assert
        Assert.That(logger1, Is.SameAs(logger2));
        Assert.That(tool1, Is.Not.SameAs(tool2));
    }

    [Test]
    public void Resolve_ComplexDependencyGraph_ResolvesCorrectly()
    {
        // Arrange
        var container = new Container();
        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>();
        container.Register<IInputValidator, InputValidator>();
        container.Register<IBasicCalculator, BasicCalculator>();
        container.Register<HelloWorldTool>();
        container.Register<MathTool>();
        container.Register<ComplexService>();

        // Act
        var complexService = container.Resolve<ComplexService>();

        // Assert
        Assert.That(complexService, Is.Not.Null);
        Assert.That(complexService.HelloTool, Is.Not.Null);
        Assert.That(complexService.MathTool, Is.Not.Null);
        Assert.That(complexService.Logger, Is.Not.Null);
    }

    private static Container ConfigureServices()
    {
        var container = new Container();

        container.Register<ILogger, ConsoleLogger>(ServiceLifetime.Singleton);
        container.Register<IMathExpressionEvaluator, NCalcExpressionEvaluator>();
        container.Register<IInputValidator, InputValidator>();
        container.Register<IBasicCalculator, BasicCalculator>();
        container.Register<IHttpClientWrapper, HttpClientWrapper>();
        container.Register<IWeatherService, WeatherApiComService>();

        container.Register<HelloWorldTool>();
        container.Register<MathTool>();
        container.Register<FileStatsTool>();
        container.Register<WeatherTool>();

        return container;
    }
}